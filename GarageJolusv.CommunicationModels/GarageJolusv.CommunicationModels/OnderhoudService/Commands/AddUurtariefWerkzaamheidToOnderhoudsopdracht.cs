namespace GarageJolusv.CommunicationModels.OnderhoudService.Commands;

public class AddUurtariefWerkzaamheidToOnderhoudsopdracht
{
    public required Guid AutoId{ get; init; }
    public required Guid WerkzaamheidId{ get; init; }
    public required int Minuten { get; init; }
    public required int Uren { get; init; }
    public required string Beschrijving { get; init; }
}