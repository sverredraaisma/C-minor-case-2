namespace GarageJolusv.CommunicationModels.AutoAdministratieService.Models;

/// <summary>
/// Class used for error responses
/// </summary>
public class Error
{
    public required string ErrorCode { get; set; }
    public required string ErrorMessage { get; set; }
}