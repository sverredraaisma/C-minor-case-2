using Nijntje.Events;

namespace GarageJolusv.CommunicationModels.AutoAdministratieService.Events;

public class OnderhoudsopdrachtSubmitted(Guid correlationId) : DomainEvent(correlationId)
{
    public required Guid AutoId{ get; init; }
    public required string Kenteken{ get; init; }
    public required string NaamEigenaar{ get; init; }
    public required uint Kilometerstand{ get; init; }
}