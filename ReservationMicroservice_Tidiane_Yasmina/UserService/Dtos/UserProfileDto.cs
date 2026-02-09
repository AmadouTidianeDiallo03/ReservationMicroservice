namespace UserService.Dtos;

public class UserProfileDto
{
    public string Id { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string? FullName { get; set; }
    public string Role { get; set; } = default!;
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? PostalCode { get; set; }
    public string? Country { get; set; }
}
