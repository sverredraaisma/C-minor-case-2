using GarageJolusv.CommunicationModels.AutoAdministratieService.Events;

namespace GarageJolusv.OnderhoudService.Models;

public class Onderhoudsopdracht
{
    public required Guid AutoId { get; init; }
    public required string Kenteken { get; init; }
    public required string EigenaarNaam { get; init; }
    public required uint Kilometerteller { get; init; }
}
