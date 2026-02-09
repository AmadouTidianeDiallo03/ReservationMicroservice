using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReservationService.Data;
using ReservationService.Dtos;
using ReservationService.Models;
using ReservationService.Services;
using System.Security.Claims;

namespace ReservationService.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ReservationsController : ControllerBase
{
    private readonly ReservationDbContext _contexte;
    private readonly IResourceServiceClient _clientRessources;
    private readonly ILogger<ReservationsController> _journal;

    public ReservationsController(
        ReservationDbContext contexte,
        IResourceServiceClient clientRessources,
        ILogger<ReservationsController> journal)
    {
        _contexte = contexte;
        _clientRessources = clientRessources;
        _journal = journal;
    }

    [HttpGet("me")]
    public async Task<ActionResult<IEnumerable<ReservationDto>>> MesReservations()
    {
        var idUtilisateur = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(idUtilisateur))
            return Unauthorized();

        var reservations = await _contexte.Reservations
            .Include(r => r.Items)
            .Where(r => r.UserId == idUtilisateur)
            .OrderByDescending(r => r.CreatedUtc)
            .Select(r => new ReservationDto
            {
                Id = r.Id,
                UserId = r.UserId,
                CreatedUtc = r.CreatedUtc,
                TotalAmount = r.TotalAmount,
                Status = r.Status.ToString(),
                PaymentTransactionId = r.PaymentTransactionId,
                Items = r.Items.Select(i => new ReservationItemDetailDto
                {
                    Id = i.Id,
                    ResourceId = i.ResourceId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    LineTotal = i.LineTotal
                }).ToList()
            })
            .ToListAsync();

        return Ok(reservations);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ReservationDto>> ObtenirReservation(int id)
    {
        var idUtilisateur = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(idUtilisateur))
            return Unauthorized();

        var reservation = await _contexte.Reservations
            .Include(r => r.Items)
            .FirstOrDefaultAsync(r => r.Id == id && r.UserId == idUtilisateur);

        if (reservation == null)
            return NotFound(new { message = "Aucune réservation trouvée avec cet identifiant." });

        return Ok(new ReservationDto
        {
            Id = reservation.Id,
            UserId = reservation.UserId,
            CreatedUtc = reservation.CreatedUtc,
            TotalAmount = reservation.TotalAmount,
            Status = reservation.Status.ToString(),
            PaymentTransactionId = reservation.PaymentTransactionId,
            Items = reservation.Items.Select(i => new ReservationItemDetailDto
            {
                Id = i.Id,
                ResourceId = i.ResourceId,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                LineTotal = i.LineTotal
            }).ToList()
        });
    }

    [HttpPost]
    public async Task<ActionResult<ReservationDto>> CreerReservation([FromBody] CreateReservationDto donnees)
    {
        var idUtilisateur = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(idUtilisateur))
            return Unauthorized();

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (donnees.Items == null || !donnees.Items.Any())
            return BadRequest(new { message = "Veuillez sélectionner au moins un article." });

        var lignesReservation = new List<ReservationItem>();
        decimal montantTotal = 0;

        foreach (var article in donnees.Items)
        {
            var disponibilite = await _clientRessources.CheckAvailabilityAsync(article.ResourceId, article.Quantity);

            if (disponibilite == null || !disponibilite.IsAvailable)
            {
                return BadRequest(new { message = $"La ressource #{article.ResourceId} n'est pas disponible en quantité suffisante." });
            }

            lignesReservation.Add(new ReservationItem
            {
                ResourceId = article.ResourceId,
                Quantity = article.Quantity,
                UnitPrice = disponibilite.Price
            });

            montantTotal += disponibilite.Price * article.Quantity;
        }

        var nouvelleReservation = new Reservation
        {
            UserId = idUtilisateur,
            TotalAmount = montantTotal,
            Status = ReservationStatus.Pending,
            Items = lignesReservation
        };

        _contexte.Reservations.Add(nouvelleReservation);
        await _contexte.SaveChangesAsync();

        foreach (var ligne in lignesReservation)
        {
            var reservationEffectuee = await _clientRessources.BookResourceAsync(ligne.ResourceId, ligne.Quantity);
            if (!reservationEffectuee)
            {
                _journal.LogWarning("Échec du blocage de la ressource {ResourceId}", ligne.ResourceId);
            }
        }

        var resultat = new ReservationDto
        {
            Id = nouvelleReservation.Id,
            UserId = nouvelleReservation.UserId,
            CreatedUtc = nouvelleReservation.CreatedUtc,
            TotalAmount = nouvelleReservation.TotalAmount,
            Status = nouvelleReservation.Status.ToString(),
            Items = nouvelleReservation.Items.Select(i => new ReservationItemDetailDto
            {
                Id = i.Id,
                ResourceId = i.ResourceId,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                LineTotal = i.LineTotal
            }).ToList()
        };

        return CreatedAtAction(nameof(ObtenirReservation), new { id = nouvelleReservation.Id }, resultat);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> AnnulerReservation(int id)
    {
        var idUtilisateur = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(idUtilisateur))
            return Unauthorized();

        var reservation = await _contexte.Reservations
            .FirstOrDefaultAsync(r => r.Id == id && r.UserId == idUtilisateur);

        if (reservation == null)
            return NotFound(new { message = "Aucune réservation trouvée avec cet identifiant." });

        if (reservation.Status == ReservationStatus.Paid)
            return BadRequest(new { message = "Une réservation payée ne peut pas être annulée." });

        reservation.Status = ReservationStatus.Cancelled;
        await _contexte.SaveChangesAsync();

        return Ok(new { message = "Votre réservation a été annulée." });
    }

    [HttpPost("{id}/confirm-payment")]
    public async Task<ActionResult> ConfirmerPaiement(int id, [FromBody] string transactionId)
    {
        var reservation = await _contexte.Reservations.FindAsync(id);

        if (reservation == null)
            return NotFound(new { message = "Aucune réservation trouvée avec cet identifiant." });

        reservation.Status = ReservationStatus.Paid;
        reservation.PaymentTransactionId = transactionId;
        await _contexte.SaveChangesAsync();

        return Ok(new { message = "Paiement enregistré avec succès." });
    }
}
