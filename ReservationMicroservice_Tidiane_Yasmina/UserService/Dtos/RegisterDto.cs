using System.ComponentModel.DataAnnotations;

namespace UserService.Dtos;

public class RegisterDto
{
    [Required(ErrorMessage = "L'adresse email est obligatoire")]
    [EmailAddress(ErrorMessage = "Format d'email invalide")]
    public string Email { get; set; } = default!;

    [Required(ErrorMessage = "Le mot de passe est obligatoire")]
    [MinLength(6, ErrorMessage = "Le mot de passe doit contenir au moins 6 caractères")]
    public string Password { get; set; } = default!;

    [Required(ErrorMessage = "Le nom complet est obligatoire")]
    [MaxLength(120, ErrorMessage = "Le nom ne peut pas dépasser 120 caractères")]
    public string FullName { get; set; } = default!;

    public string Role { get; set; } = "Client";
}
