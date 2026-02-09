using System.ComponentModel.DataAnnotations;

namespace PaymentService.Dtos;

public class CreatePaymentDto
{
    [Required(ErrorMessage = "L'identifiant de réservation est obligatoire")]
    public int ReservationId { get; set; }

    [Required(ErrorMessage = "Le montant est obligatoire")]
    [Range(0.01, 999999, ErrorMessage = "Le montant doit être positif")]
    public decimal Amount { get; set; }

    [MaxLength(3)]
    public string Currency { get; set; } = "EUR";
}
