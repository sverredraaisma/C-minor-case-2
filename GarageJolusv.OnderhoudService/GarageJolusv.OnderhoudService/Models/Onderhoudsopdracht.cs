using GarageJolusv.CommunicationModels.AutoAdministratieService.Events;

namespace GarageJolusv.OnderhoudService.Models;

public class Onderhoudsopdracht
{
    public int Id { get; set; }

    public required Guid AutoId { get; init; }
    public required string Kenteken { get; init; }
    public required string NaamEigenaar { get; init; }
    public required uint Kilometerstand { get; init; }
}
