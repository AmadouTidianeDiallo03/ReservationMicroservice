using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReservationService.Models;

public enum ReservationStatus
{
    Pending = 0,
    Confirmed = 1,
    Paid = 2,
    Cancelled = 3
}

public class Reservation
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = default!;

    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    public ReservationStatus Status { get; set; } = ReservationStatus.Pending;

    public List<ReservationItem> Items { get; set; } = new();

    public string? PaymentTransactionId { get; set; }
}
