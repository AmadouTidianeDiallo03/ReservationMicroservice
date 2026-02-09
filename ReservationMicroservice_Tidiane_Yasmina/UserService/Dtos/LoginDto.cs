using System.ComponentModel.DataAnnotations;

namespace UserService.Dtos;

public class LoginDto
{
    [Required(ErrorMessage = "L'adresse email est obligatoire")]
    [EmailAddress(ErrorMessage = "Format d'email invalide")]
    public string Email { get; set; } = default!;

    [Required(ErrorMessage = "Le mot de passe est obligatoire")]
    public string Password { get; set; } = default!;
}
