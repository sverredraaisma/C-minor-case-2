using GarageJolusv.CommunicationModels.AutoAdministratieService.Models;

namespace GarageJolusv.AutoAdministratieService.Models;

public class Onderhoudsopdracht
{
    public required uint Kilometerstand{ get; set; }
    public required string Merk { get; set; }
    public required string Type { get; set; }
    public required MotorTypes MotorType { get; set; }
    public required string Onderhoudsomschrijving { get; set; }
    public bool IsApkKeuring { get; set; }
}