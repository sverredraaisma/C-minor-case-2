namespace GarageJolusv.CommunicationModels.AutoAdministratieService.Commands.Onderhoudsopdracht;

/// <summary>
/// Communicates the result of the <see cref="CreateOnderhoudsopdracht"/> command.
/// </summary>
public record CreateOnderhoudsopdrachtResponse
{
    /// <summary>
    /// A message to display to the user
    /// </summary>
    public required string Message{ get; init; }
    
    /// <summary>
    /// If the command completed successfully or not
    /// </summary>
    public required bool Success{ get; init; }
}