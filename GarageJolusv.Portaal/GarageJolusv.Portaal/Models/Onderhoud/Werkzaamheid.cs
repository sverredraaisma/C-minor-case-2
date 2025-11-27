namespace GarageJolusv.Portaal.Models.Onderhoud;

public class Werkzaamheid
{
    public Guid Id { get; set; }
    public string Naam { get; set; }
    public Decimal Prijs { get; set; }
    public bool PerUur { get; set; }
}