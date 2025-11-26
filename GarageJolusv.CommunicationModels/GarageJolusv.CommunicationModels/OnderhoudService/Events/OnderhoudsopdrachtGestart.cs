using Nijntje.Events;

namespace GarageJolusv.CommunicationModels.OnderhoudService.Events;

/// <summary>
/// De onderhoudsopdracht is gestart
/// </summary>
/// <remarks>
/// <b>Routing Keys:</b>
/// <list type="bullet">
///     <item>GarageJolusv.OnderhoudService.OnderhoudsopdrachtGestart</item>
/// </list>
/// </remarks>
public class OnderhoudsopdrachtGestart(Guid correlationId) : DomainEvent(correlationId)
{
    public Guid autoId { get; set; }
}
