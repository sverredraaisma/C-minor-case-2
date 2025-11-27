// Stryker disable all
namespace GarageJolusv.OnderhoudService.Models;

public class UurtariefWerkzaamheid
{
    public Guid Id { get; set; }
    public string Beschrijving { get; set; }
    public int Uren { get; set; }
    public int Minuten { get; set; }
    public Werkzaamheid Werkzaamheid { get; set; }
}