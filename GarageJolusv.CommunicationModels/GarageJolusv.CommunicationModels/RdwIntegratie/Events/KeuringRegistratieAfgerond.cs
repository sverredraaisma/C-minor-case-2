using Nijntje.Events;

namespace GarageJolusv.CommunicationModels.RdwIntegratie.Events;
/// <summary>
/// De Rdw registratie is afgerond en het resultaat is binnen
/// </summary>
/// <remarks>
/// <b>Routing Keys:</b>
/// <list type="bullet">
///     <item>GarageJolusv.RdwIntegratie.KeuringRegistratieAfgerond</item>
/// </list>
/// </remarks>
public class KeuringRegistratieAfgerond(Guid correlationId) : DomainEvent(correlationId)
{
    public required Guid AutoId { get; init; }
    public required bool HasSteekproef { get; init; }
}