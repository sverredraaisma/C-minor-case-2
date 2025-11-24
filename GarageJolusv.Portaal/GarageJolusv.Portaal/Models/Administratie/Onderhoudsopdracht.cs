using System.ComponentModel.DataAnnotations;

namespace GarageJolusv.Portaal.Models.Administratie;

public class Onderhoudsopdracht
{
    [Required(ErrorMessage = "Het kenteken is verplicht.")] 
    [MaxLength(20, ErrorMessage = "Het kenteken mag niet langer zijn dan 20 tekens.")]
    public string Kenteken { get; set; } = null!;
    
    [Required(ErrorMessage = "De naam van de eigenaar is verplicht.")] 
    [MaxLength(200, ErrorMessage = "De naam van de eigenaar mag niet langer zijn dan 200 tekens.")]
    public string NaamEigenaar { get; set; } = null!;
    
    [Required(ErrorMessage = "De kilometerstand is verplicht.")]
    [Range(0, uint.MaxValue, ErrorMessage = "De kilometerstand moet groter zijn dan 0.")]
    public long Kilometerstand { get; set; }
}