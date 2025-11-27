using System.ComponentModel.DataAnnotations;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Models;

namespace GarageJolusv.Portaal.Models.Administratie;

public class Onderhoudsopdracht
{
    [Required(ErrorMessage = "Het kenteken is verplicht.")] 
    [MaxLength(20, ErrorMessage = "Het kenteken mag niet langer zijn dan 20 tekens.")]
    public string Kenteken { get; set; } = null!;
    
    [Required(ErrorMessage = "De naam van de eigenaar is verplicht.")] 
    [MaxLength(200, ErrorMessage = "De naam van de eigenaar mag niet langer zijn dan 200 tekens.")]
    public string NaamBestuurder { get; set; } = null!;
    
    [Required(ErrorMessage = "Het telefoonnummer is verplicht.")] 
    [Phone(ErrorMessage = "Het telefoonnummer is niet geldig.")]
    public string Telefoonnummer { get; set; } = null!;

    [Required(ErrorMessage = "Het adres is verplicht.")]
    [MaxLength(200, ErrorMessage = "Het adres mag niet langer zijn dan 200 tekens.")]
    public string Adres { get; set; } = null!;
    
    public Guid? LeaseBedrijfId { get; set; }

    [Required(ErrorMessage = "De kilometerstand is verplicht.")]
    [Range(0, uint.MaxValue, ErrorMessage = "De kilometerstand moet groter zijn dan 0.")]
    public long Kilometerstand { get; set; }

    [Required(ErrorMessage = "Het merk is verplicht.")]
    [MaxLength(100, ErrorMessage = "Het merk mag niet langer zijn dan 100 tekens.")]
    public string Merk { get; set; } = null!;

    [Required(ErrorMessage = "Het type is verplicht.")]
    [MaxLength(100, ErrorMessage = "Het type mag niet langer zijn dan 100 tekens.")]
    public string Type { get; set; } = null!;

    [Required(ErrorMessage = "Het motor type is verplicht.")]
    public MotorTypes? MotorType { get; set; }

    [Required(ErrorMessage = "De onderhoudsomschrijving is verplicht.")]
    [MaxLength(1000, ErrorMessage = "De onderhoudsomschrijving mag niet langer zijn dan 1000 tekens.")]
    public string Onderhoudsomschrijving { get; set; } = null!;

    public bool IsApkKeuring { get; set; }
}