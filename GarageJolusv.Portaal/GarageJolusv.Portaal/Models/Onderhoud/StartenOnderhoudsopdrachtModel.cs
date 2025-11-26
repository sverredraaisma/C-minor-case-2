using System.ComponentModel.DataAnnotations;

namespace GarageJolusv.Portaal.Models.Onderhoud;

public class StartenOnderhoudsopdrachtModel
{
    [Required(ErrorMessage = "Kilometerstand is verplicht")]
    [Range(1, int.MaxValue, ErrorMessage = "Kilometerstand moet groter zijn dan 0")]
    public int Kilometerstand { get; set; }
}