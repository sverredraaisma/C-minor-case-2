using GarageJolusv.CommunicationModels.AutoAdministratieService.Models;
using Nijntje.Events;

namespace GarageJolusv.CommunicationModels.AutoAdministratieService.Events;

/// <summary>
/// Een onderhoudsopdracht is aangemeld. <br/>
/// <br/>
/// <b>Routing Keys:</b>
/// <list type="bullet">
///     <item>GarageJolusv.AutoAdministratieService.OnderhoudsopdrachtSubmitted</item>
/// </list>
/// </summary>
public class OnderhoudsopdrachtSubmitted(Guid correlationId) : DomainEvent(correlationId)
{
    public required Guid AutoId{ get; init; }
    public required string Kenteken{ get; init; }
    public required string NaamEigenaar{ get; init; }
    public required uint Kilometerstand{ get; init; }
    public required string Telefoonnummer{ get; init; }
    public required string Merk { get; init; }
    public required string Type { get; init; }
    public required MotorTypes MotorType{ get; init; }
    public required string Onderhoudsomschrijving { get; init; }
    public bool IsApkKeuring { get; init; } = false;
}