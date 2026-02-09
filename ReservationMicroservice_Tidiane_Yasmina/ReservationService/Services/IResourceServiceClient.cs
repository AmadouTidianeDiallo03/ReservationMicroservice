namespace ReservationService.Services;

public interface IResourceServiceClient
{
    Task<ResourceAvailabilityDto?> CheckAvailabilityAsync(int resourceId, int quantity);
    Task<bool> BookResourceAsync(int resourceId, int quantity);
}

public class ResourceAvailabilityDto
{
    public int ResourceId { get; set; }
    public int Available { get; set; }
    public int Requested { get; set; }
    public bool IsAvailable { get; set; }
    public decimal Price { get; set; }
}
