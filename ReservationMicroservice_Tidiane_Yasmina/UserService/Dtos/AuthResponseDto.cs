namespace UserService.Dtos;

public class AuthResponseDto
{
    public string Token { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string UserId { get; set; } = default!;
    public string Role { get; set; } = default!;
    public DateTime Expiration { get; set; }
}
