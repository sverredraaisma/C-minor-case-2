namespace GarageJolusv.CommunicationModels.AutoAdministratieService.Commands;

public class Error
{
    public required string ErrorCode { get; set; }
    public required string ErrorMessage { get; set; }
}