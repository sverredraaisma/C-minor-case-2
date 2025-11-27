namespace GarageJolusv.CommunicationModels.AutoAdministratieService.Models;

public class LeaseBedrijf
{
    public Guid Id { get; set; }
    public required string Naam { get; set; }
    public required string Telefoonnummer { get; set; }
    public required string Adres { get; set; }
}