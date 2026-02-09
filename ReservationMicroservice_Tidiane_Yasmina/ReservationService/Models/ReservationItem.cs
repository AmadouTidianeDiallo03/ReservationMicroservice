using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReservationService.Models;

public class ReservationItem
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int ReservationId { get; set; }

    public Reservation? Reservation { get; set; }

    [Required]
    public int ResourceId { get; set; }

    [Required]
    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    [NotMapped]
    public decimal LineTotal => UnitPrice * Quantity;
}
