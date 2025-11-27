using System.ComponentModel.DataAnnotations;

namespace GarageJolusv.Portaal.Models.Onderhoud;

public class UurtariefWerkzaamheid
{
    public Werkzaamheid Werkzaamheid { get; set; }
    public int Uren { get; set; }
    public int Minuten  { get; set; }
    [Required(ErrorMessage = "Een beschrijving is verplicht.")] 
    [MaxLength(200, ErrorMessage = "Een beschrijving mag niet langer zijn dan 200 tekens.")]
    public string beschrijving { get; set; }

    public decimal Prijs()
    {
        var prijs = Werkzaamheid.Prijs * (Uren + (Minuten / 60m));
        
        return Math.Round(prijs, 2);
    }
}