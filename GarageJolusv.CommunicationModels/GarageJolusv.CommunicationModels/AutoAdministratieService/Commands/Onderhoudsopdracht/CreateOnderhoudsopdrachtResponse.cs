namespace GarageJolusv.CommunicationModels.AutoAdministratieService.Commands.Onderhoudsopdracht;

public record CreateOnderhoudsopdrachtResponse
{
    public required string Message{ get; init; }
    public required bool Success{ get; init; }
}