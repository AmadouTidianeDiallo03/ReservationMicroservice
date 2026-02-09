namespace PaymentService.Dtos;

public class PaymentDto
{
    public int Id { get; set; }
    public string UserId { get; set; } = default!;
    public int ReservationId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = default!;
    public string Status { get; set; } = default!;
    public DateTime CreatedUtc { get; set; }
    public string? StripeClientSecret { get; set; }
    public string? ErrorMessage { get; set; }
}
