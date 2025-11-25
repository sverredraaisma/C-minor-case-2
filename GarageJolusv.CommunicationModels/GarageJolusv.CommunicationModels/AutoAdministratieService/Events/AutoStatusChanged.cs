using GarageJolusv.CommunicationModels.AutoAdministratieService.Models;
using Nijntje.Events;

namespace GarageJolusv.CommunicationModels.AutoAdministratieService.Events;

/// <summary>
/// De status van een auto is veranderd. <br/>
/// <br/>
/// <b>Routing Keys: (depends on the status)</b>
/// <list type="bullet">
///     <item>GarageJolusv.AutoAdministratieService.AutoStatusChanged.Aangemeld</item>
///     <item>GarageJolusv.AutoAdministratieService.AutoStatusChanged.InOnderhoudGenomen</item>
///     <item>GarageJolusv.AutoAdministratieService.AutoStatusChanged.KlaarGemeld</item>
///     <item>GarageJolusv.AutoAdministratieService.AutoStatusChanged.InSteekProef</item>
///     <item>GarageJolusv.AutoAdministratieService.AutoStatusChanged.Afgemeld</item>
///     <item>GarageJolusv.AutoAdministratieService.AutoStatusChanged.BestuurderGebeld</item>
///     <item>GarageJolusv.AutoAdministratieService.AutoStatusChanged.Opgehaald</item>
///     <item>GarageJolusv.AutoAdministratieService.AutoStatusChanged.InSysteem</item>
/// </list>
/// </summary>
/// <param name="correlationId">Correlation id of the previous event if applicable</param>
public class AutoStatusChanged(Guid correlationId) : DomainEvent(correlationId)
{
    public required Guid AutoId { get; init; }
    public required AutoStatus Status { get; init; }
}