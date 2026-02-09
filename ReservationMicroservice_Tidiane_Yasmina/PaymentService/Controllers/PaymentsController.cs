using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PaymentService.Data;
using PaymentService.Dtos;
using PaymentService.Models;
using PaymentService.Services;
using System.Security.Claims;

namespace PaymentService.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class PaymentsController : ControllerBase
{
    private readonly PaymentDbContext _contexte;
    private readonly IStripePaymentService _serviceStripe;
    private readonly ILogger<PaymentsController> _journal;

    public PaymentsController(
        PaymentDbContext contexte,
        IStripePaymentService serviceStripe,
        ILogger<PaymentsController> journal)
    {
        _contexte = contexte;
        _serviceStripe = serviceStripe;
        _journal = journal;
    }

    [HttpPost("checkout")]
    public async Task<ActionResult<PaymentDto>> InitierPaiement([FromBody] CreatePaymentDto donnees)
    {
        var idUtilisateur = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(idUtilisateur))
            return Unauthorized();

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var paiementExistant = await _contexte.PaymentTransactions
            .FirstOrDefaultAsync(p => p.ReservationId == donnees.ReservationId && p.Status == PaymentStatus.Succeeded);

        if (paiementExistant != null)
            return BadRequest(new { message = "Un paiement a déjà été effectué pour cette réservation." });

        var (succes, clientSecret, messageErreur) = await _serviceStripe.CreatePaymentIntentAsync(
            donnees.Amount,
            donnees.Currency,
            idUtilisateur,
            donnees.ReservationId);

        var transaction = new PaymentTransaction
        {
            UserId = idUtilisateur,
            ReservationId = donnees.ReservationId,
            Amount = donnees.Amount,
            Currency = donnees.Currency,
            Status = succes ? PaymentStatus.Pending : PaymentStatus.Failed,
            StripeClientSecret = clientSecret,
            ErrorMessage = messageErreur
        };

        _contexte.PaymentTransactions.Add(transaction);
        await _contexte.SaveChangesAsync();

        if (!succes)
            return BadRequest(new { message = messageErreur ?? "Échec de l'initialisation du paiement." });

        return Ok(new PaymentDto
        {
            Id = transaction.Id,
            UserId = transaction.UserId,
            ReservationId = transaction.ReservationId,
            Amount = transaction.Amount,
            Currency = transaction.Currency,
            Status = transaction.Status.ToString(),
            CreatedUtc = transaction.CreatedUtc,
            StripeClientSecret = transaction.StripeClientSecret
        });
    }

    [HttpGet("{id}/status")]
    public async Task<ActionResult<PaymentDto>> ConsulterStatut(int id)
    {
        var idUtilisateur = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(idUtilisateur))
            return Unauthorized();

        var paiement = await _contexte.PaymentTransactions
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == idUtilisateur);

        if (paiement == null)
            return NotFound(new { message = "Aucun paiement trouvé avec cette référence." });

        return Ok(new PaymentDto
        {
            Id = paiement.Id,
            UserId = paiement.UserId,
            ReservationId = paiement.ReservationId,
            Amount = paiement.Amount,
            Currency = paiement.Currency,
            Status = paiement.Status.ToString(),
            CreatedUtc = paiement.CreatedUtc,
            ErrorMessage = paiement.ErrorMessage
        });
    }

    [HttpGet("me")]
    public async Task<ActionResult<IEnumerable<PaymentDto>>> MesPaiements()
    {
        var idUtilisateur = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(idUtilisateur))
            return Unauthorized();

        var paiements = await _contexte.PaymentTransactions
            .Where(p => p.UserId == idUtilisateur)
            .OrderByDescending(p => p.CreatedUtc)
            .Select(p => new PaymentDto
            {
                Id = p.Id,
                UserId = p.UserId,
                ReservationId = p.ReservationId,
                Amount = p.Amount,
                Currency = p.Currency,
                Status = p.Status.ToString(),
                CreatedUtc = p.CreatedUtc,
                ErrorMessage = p.ErrorMessage
            })
            .ToListAsync();

        return Ok(paiements);
    }

    [AllowAnonymous]
    [HttpPost("webhook")]
    public async Task<IActionResult> WebhookStripe()
    {
        _journal.LogInformation("Notification webhook Stripe reçue");
        return Ok();
    }

    [HttpPost("{id}/simulate-success")]
    public async Task<ActionResult> SimulerSucces(int id)
    {
        var idUtilisateur = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(idUtilisateur))
            return Unauthorized();

        var paiement = await _contexte.PaymentTransactions
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == idUtilisateur);

        if (paiement == null)
            return NotFound(new { message = "Aucun paiement trouvé avec cette référence." });

        if (paiement.Status == PaymentStatus.Succeeded)
            return BadRequest(new { message = "Ce paiement est déjà validé." });

        paiement.Status = PaymentStatus.Succeeded;
        await _contexte.SaveChangesAsync();

        _journal.LogInformation("Simulation de paiement #{PaymentId} réussi pour la réservation #{ReservationId}", 
            id, paiement.ReservationId);

        return Ok(new { message = "Paiement simulé avec succès.", idPaiement = id, statut = "Succeeded" });
    }
}
