namespace GarageJolusv.CommunicationModels.AutoAdministratieService.Models;

public class Auto
{
    public Guid Id { get; set; }
    public required string NaamBestuurder { get; set; }
    public required string Telefoonnummer { get; set; }
    public required string Kenteken { get; set; }
    public required string Adres { get; set; }
    public string? LeaseBedrijf { get; set; }
    public AutoStatus Status { get; set; } = AutoStatus.InSysteem;
}