using System.ComponentModel.DataAnnotations;

namespace ResourceService.Dtos;

public class CreateResourceDto
{
    [Required(ErrorMessage = "Le titre est obligatoire")]
    [MaxLength(180, ErrorMessage = "Le titre ne peut pas dépasser 180 caractères")]
    public string Title { get; set; } = default!;

    [MaxLength(2000, ErrorMessage = "La description ne peut pas dépasser 2000 caractères")]
    public string? Description { get; set; }

    [Range(0, 999999, ErrorMessage = "Le prix doit être compris entre 0 et 999999")]
    public decimal Price { get; set; }

    [MaxLength(120)]
    public string? Category { get; set; }

    [MaxLength(120)]
    public string? Location { get; set; }

    public DateTime? DateTimeUtc { get; set; }

    public string? ImageUrl { get; set; }

    public int? Capacity { get; set; }
}
