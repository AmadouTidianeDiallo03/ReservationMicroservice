using System.ComponentModel.DataAnnotations;

namespace ReservationService.Dtos;

public class CreateReservationDto
{
    [Required(ErrorMessage = "La liste des articles est obligatoire")]
    public List<ReservationItemDto> Items { get; set; } = new();
}

public class ReservationItemDto
{
    [Required(ErrorMessage = "L'identifiant de la ressource est obligatoire")]
    public int ResourceId { get; set; }

    [Required(ErrorMessage = "La quantité est obligatoire")]
    [Range(1, 100, ErrorMessage = "La quantité doit être comprise entre 1 et 100")]
    public int Quantity { get; set; }
}
