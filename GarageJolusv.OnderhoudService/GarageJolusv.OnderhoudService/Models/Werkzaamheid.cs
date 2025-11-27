// Stryker disable all
using System.Text.Json.Serialization;

namespace GarageJolusv.OnderhoudService.Models;

public class Werkzaamheid
{
    public Guid Id { get; set; }
    public string Naam { get; set; }
    public Decimal Prijs { get; set; }
    public bool PerUur { get; set; }
    [JsonIgnore]
    public ICollection<Onderhoudsopdracht> Onderhoudsopdrachten { get; set; } = new List<Onderhoudsopdracht>(); 
}