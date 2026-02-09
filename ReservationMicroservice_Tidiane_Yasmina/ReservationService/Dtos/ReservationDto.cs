namespace ReservationService.Dtos;

public class ReservationDto
{
    public int Id { get; set; }
    public string UserId { get; set; } = default!;
    public DateTime CreatedUtc { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = default!;
    public List<ReservationItemDetailDto> Items { get; set; } = new();
    public string? PaymentTransactionId { get; set; }
}

public class ReservationItemDetailDto
{
    public int Id { get; set; }
    public int ResourceId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}
