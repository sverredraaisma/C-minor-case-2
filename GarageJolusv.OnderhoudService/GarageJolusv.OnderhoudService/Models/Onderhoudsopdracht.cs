using GarageJolusv.CommunicationModels.AutoAdministratieService.Events;
using System.ComponentModel.DataAnnotations;

namespace GarageJolusv.OnderhoudService.Models;

public class Onderhoudsopdracht
{
    public int Id { get; set; }

    public required Guid AutoId { get; init; }
    public required string Kenteken { get; init; }
    public required string NaamEigenaar { get; init; }
    public required uint Kilometerstand { get; init; }

    public OnderhoudsopdrachtStatus Status { get; set; } = OnderhoudsopdrachtStatus.NietGestart;
    public uint MonteurKilometerstand { get; set; } = 0;

    [Timestamp]
    public byte[]? RowVersion { get; set; }
}
