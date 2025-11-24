namespace GarageJolusv.RdwIntegratie.Models;

public class RegistratieVerzoek
{
    public Guid Id { get; set; }
    public Auto Auto { get; set; }
    public DateTime RegistratieDatum { get; set; }
    public string FilePath { get; set; }
}