namespace ResourceService.Dtos;

public class ResourceDto
{
    public int Id { get; set; }
    public string Title { get; set; } = default!;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string? Category { get; set; }
    public string? Location { get; set; }
    public DateTime? DateTimeUtc { get; set; }
    public string? ImageUrl { get; set; }
    public int? Capacity { get; set; }
    public int? Booked { get; set; }
    public int? Available => Capacity.HasValue && Booked.HasValue ? Capacity - Booked : null;
    public string? ProviderUserId { get; set; }
}
