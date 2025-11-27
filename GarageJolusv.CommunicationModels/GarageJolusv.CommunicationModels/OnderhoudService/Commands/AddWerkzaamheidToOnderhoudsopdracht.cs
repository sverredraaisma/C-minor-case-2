namespace GarageJolusv.CommunicationModels.OnderhoudService.Commands;

public class AddWerkzaamheidToOnderhoudsopdracht
{
    public required Guid AutoId{ get; init; }
    public required Guid WerkzaamheidId{ get; init; }
}