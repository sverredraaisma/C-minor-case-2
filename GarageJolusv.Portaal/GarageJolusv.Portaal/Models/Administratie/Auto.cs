namespace GarageJolusv.Portaal.Models.Administratie;

public class Auto
{
    public Guid Id { get; set; }
    public required string NaamEigenaar { get; set; }
    public required string Kenteken { get; set; }
    public required string Telefoonnummer { get; set; }
    public AutoStatus Status { get; set; } = AutoStatus.InSysteem;
}