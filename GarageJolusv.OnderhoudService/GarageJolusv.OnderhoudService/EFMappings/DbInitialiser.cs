// Stryker disable all
using GarageJolusv.OnderhoudService.Models;
using Microsoft.EntityFrameworkCore;

namespace GarageJolusv.OnderhoudService.EFMappings;

public class DbInitialiser
{
    public static void Initialize(OnderhoudDbContext context)
    {
        if (context.Werkzaamheden.Any()) return;

        var werkzaamhedenList = new List<Werkzaamheid>
        {
            new Werkzaamheid { Naam = "Winter Check Basis", Prijs = 13.02m, PerUur = false},
            new Werkzaamheid { Naam = "Grote Onderhoudsinspectie", Prijs = 447.79m, PerUur = false},
            new Werkzaamheid { Naam = "Kleine Onderhoudsinspectie", Prijs = 248.66m, PerUur = false},
            new Werkzaamheid { Naam = "APK", Prijs = 65.34m, PerUur = false},
            new Werkzaamheid { Naam = "Vakgarage Pechhulp", Prijs = 52.26m, PerUur = false},
            new Werkzaamheid { Naam = "Remblokken Voorzijde", Prijs = 139.43m, PerUur = false},
            new Werkzaamheid { Naam = "Bandenwissel", Prijs = 62.73m, PerUur = false},
            new Werkzaamheid { Naam = "Bandenwissel Zonder Velg", Prijs = 115.05m, PerUur = false},
            new Werkzaamheid { Naam = "Winter Check Premium", Prijs = 91.51m, PerUur = false},
            new Werkzaamheid { Naam = "Welkomstcheck", Prijs = 91.51m, PerUur = false},
            new Werkzaamheid { Naam = "Remblokken Achterzijde", Prijs = 157.15m, PerUur = false},
            new Werkzaamheid { Naam = "Remschijven en -blokken Voorzijde", Prijs = 355.17m, PerUur = false},
            new Werkzaamheid { Naam = "Remschijven en -blokken Achterzijde", Prijs = 304.20m, PerUur = false},
            new Werkzaamheid { Naam = "Uitlaat Achterdemper", Prijs = 279.19m, PerUur = false},
            new Werkzaamheid { Naam = "Accu", Prijs = 227.68m, PerUur = false},
            new Werkzaamheid { Naam = "Koppeling", Prijs = 819.80m, PerUur = false},
            new Werkzaamheid { Naam = "Interieur Filter", Prijs = 63.45m, PerUur = false},
            new Werkzaamheid { Naam = "Schokdempers Voorzijde", Prijs = 566.13m, PerUur = false},
            new Werkzaamheid { Naam = "Schokdempers Achterzijde", Prijs = 319.55m, PerUur = false},
            new Werkzaamheid { Naam = "Ruitenwisser Voorzijde", Prijs = 54.53m, PerUur = false},
            new Werkzaamheid { Naam = "Distributieriem", Prijs = 704.48m, PerUur = false},
            new Werkzaamheid { Naam = "Ruitenwisser Achterzijde", Prijs = 16.26m, PerUur = false},
            new Werkzaamheid { Naam = "Aircocheck & Refresh", Prijs = 13.02m, PerUur = false},
            new Werkzaamheid { Naam = "Aankoopkeuring", Prijs = 194.92m, PerUur = false},
            new Werkzaamheid { Naam = "Airco Combi Service Beurt", Prijs = 194.92m, PerUur = false},
            new Werkzaamheid { Naam = "Airco Reiniging & Refresh", Prijs = 39.18m, PerUur = false},
            new Werkzaamheid { Naam = "Uurtarieven Onderhoud", Prijs = 104.65m, PerUur = true},
        };

        context.AddRange(werkzaamhedenList);
        context.SaveChanges();
    }
}
