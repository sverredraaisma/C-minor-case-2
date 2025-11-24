namespace GarageJolusv.RdwIntegratie.Models;

public class RegistratieReactie
{
    public Guid Id { get; set; }
    public Auto Auto { get; set; }
    public RegistratieVerzoek RegistratieVerzoek { get; set; }
    
    public bool Resultaat { get; set; }
    public DateTime ReactieDatum { get; set; }
    public string FilePath { get; set; }
}