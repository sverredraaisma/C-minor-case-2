using Nijntje.Events;

namespace GarageJolusv.CommunicationModels.OnderhoudService.Events;

/// <summary>
/// De onderhoudsopdracht is afgerond
/// </summary>
/// <remarks>
/// <b>Routing Keys:</b>
/// <list type="bullet">
///     <item>GarageJolusv.OnderhoudService.OnderhoudsopdrachtAfgerond.Apk</item>
///     <item>GarageJolusv.OnderhoudService.OnderhoudsopdrachtAfgerond.Standaard</item>
/// </list>
/// </remarks>
public class OnderhoudsopdrachtAfgerond(Guid correlationId) : DomainEvent(correlationId)
{
    public required Guid AutoId { get; init; }
    public required string Kenteken { get; init; }
    public required string NaamEigenaar { get; init; }
    public required uint Kilometerstand { get; init; }
    public required DateTime Keuringsdatum { get; init; }
}
