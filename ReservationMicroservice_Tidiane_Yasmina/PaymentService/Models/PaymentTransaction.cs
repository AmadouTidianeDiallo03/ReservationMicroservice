using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PaymentService.Models;

public enum PaymentStatus
{
    Pending = 0,
    Succeeded = 1,
    Failed = 2,
    Cancelled = 3
}

public class PaymentTransaction
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = default!;

    public int ReservationId { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [MaxLength(3)]
    public string Currency { get; set; } = "EUR";

    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;

    public string? StripePaymentIntentId { get; set; }

    public string? StripeClientSecret { get; set; }

    public string? ErrorMessage { get; set; }
}
