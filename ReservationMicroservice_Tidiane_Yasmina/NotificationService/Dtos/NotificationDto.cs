using System.ComponentModel.DataAnnotations;

namespace NotificationService.Dtos;

public class NotificationDto
{
    [Required(ErrorMessage = "Le type de notification est obligatoire")]
    public string Type { get; set; } = "Email";

    [Required(ErrorMessage = "Le destinataire est obligatoire")]
    public string To { get; set; } = default!;

    public string? Subject { get; set; }

    [Required(ErrorMessage = "Le message est obligatoire")]
    public string Message { get; set; } = default!;
}
