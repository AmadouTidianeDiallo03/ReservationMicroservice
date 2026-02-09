using Microsoft.AspNetCore.Mvc;
using NotificationService.Dtos;
using System.ComponentModel.DataAnnotations;

namespace NotificationService.Controllers;

[Route("api/[controller]")]
[ApiController]
public class NotificationsController : ControllerBase
{
    private readonly ILogger<NotificationsController> _journal;

    public NotificationsController(ILogger<NotificationsController> journal)
    {
        _journal = journal;
    }

    [HttpPost("send")]
    public ActionResult EnvoyerNotification([FromBody] NotificationDto donnees)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        _journal.LogInformation("[DEMO] Type: {Type} - Destinataire: {To}", donnees.Type, donnees.To);
        _journal.LogInformation("[DEMO] Objet: {Subject}", donnees.Subject);
        _journal.LogInformation("[DEMO] Contenu: {Message}", donnees.Message);

        return Ok(new
        {
            succes = true,
            message = $"Notification {donnees.Type} envoyée à {donnees.To}",
            horodatage = DateTime.UtcNow,
            type = donnees.Type
        });
    }

    [HttpPost("confirm-reservation")]
    public ActionResult ConfirmerReservation([FromBody] ConfirmationReservationDto donnees)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        _journal.LogInformation("[DEMO] Email de confirmation envoyé à {Email}", donnees.Email);
        _journal.LogInformation("[DEMO] Réservation #{ReservationId} - Montant: {Amount:C}", 
            donnees.ReservationId, donnees.Amount);

        return Ok(new
        {
            succes = true,
            message = $"Confirmation envoyée à {donnees.Email}",
            numeroReservation = donnees.ReservationId,
            horodatage = DateTime.UtcNow
        });
    }
}

public class ConfirmationReservationDto
{
    [Required(ErrorMessage = "L'adresse email est requise")]
    [EmailAddress(ErrorMessage = "Format d'email invalide")]
    public string Email { get; set; } = default!;

    [Required(ErrorMessage = "Le numéro de réservation est requis")]
    public int ReservationId { get; set; }

    [Required(ErrorMessage = "Le montant est requis")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Le montant doit être positif")]
    public decimal Amount { get; set; }

    public List<string> Items { get; set; } = new();
}
