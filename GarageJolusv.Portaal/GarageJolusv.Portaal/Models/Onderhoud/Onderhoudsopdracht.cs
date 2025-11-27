using GarageJolusv.CommunicationModels.AutoAdministratieService.Models;

namespace GarageJolusv.Portaal.Models.Onderhoud;

public class Onderhoudsopdracht
{
    public int Id { get; set; }
    public required Guid AutoId { get; init; }
    public required string Kenteken { get; init; }
    public required string NaamEigenaar { get; init; }
    public required string Telefoonnummer { get; init; }
    public required string Merk { get; init; }
    public required string Type { get; init; }
    public required string MotorType { get; init; }
    public required uint Kilometerstand { get; init; }
    public required string Onderhoudsomschrijving { get; init; }
    public bool IsApkKeuring { get; init; } = false;
    public int MonteurKilometerstand { get; set; } = 0;
    public string Status { get; set; }
    public ICollection<Werkzaamheid> Werkzaamheden { get; set; } = new List<Werkzaamheid>();
    public ICollection<UurtariefWerkzaamheid> UurtariefWerkzaamheden { get; set; } = new List<UurtariefWerkzaamheid>();
}
