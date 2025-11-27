// Stryker disable all

using System.Diagnostics.CodeAnalysis;
using GarageJolusv.AutoAdministratieService.Models;

namespace GarageJolusv.AutoAdministratieService.EFMappings;
[ExcludeFromCodeCoverage]
public static class LeaseBedrijfSeed
{
    public static void Initialize(AutoAdministratieContext context)
    {
        if (context.LeaseBedrijven.Any()) return;

        var leaseBedrijvenList = new List<LeaseBedrijf>
        {
            new(){Naam = "123Carlease BV", Telefoonnummer = "040-7524753", Adres = "Jan Steenstraat 45, 1012 AB Amsterdam"},
            new(){Naam = "@ AutoLeaseCenter B.V.", Telefoonnummer = "020-5622402", Adres = "Beethovenlaan 210, 5611 EJ Eindhoven"},
            new(){Naam = "ActivLease", Telefoonnummer = "040-7824776", Adres = "Koninginnelaan 33, 2585 CD Den Haag"},
            new(){Naam = "ALD Automotive", Telefoonnummer = "010-3622327", Adres = "Prinsengracht 78, 1015 DX Amsterdam"},
            new(){Naam = "Arval", Telefoonnummer = "016-1023251", Adres = "Willemstraat 112, 3012 JP Rotterdam"},
            new(){Naam = "Autobedrijf Arjan van Houtum", Telefoonnummer = "030-4015128", Adres = "Mozartplein 7, 6543 AB Nijmegen"},
            new(){Naam = "Autolease Twente B.V.", Telefoonnummer = "0371-021816", Adres = "Van Goghstraat 22, 7521 AG Enschede"},
            new(){Naam = "Autoradam Almere Oost B.V.", Telefoonnummer = "0492-435590", Adres = "Parkweg 123, 1311 AJ Almere"},
            new(){Naam = "B.V. Multirent", Telefoonnummer = "040-3125114", Adres = "Rembrandtlaan 88, 3582 LT Utrecht"},
            new(){Naam = "Blankert Shortlease BV", Telefoonnummer = "020-4720786", Adres = "Vondelweg 99, 2012 HJ Haarlem"},
            new(){Naam = "Boxsons Lease", Telefoonnummer = "040-5513479", Adres = "De Ruyterstraat 5, 3311 AX Dordrecht"},
            new(){Naam = "Bronkhorst Lease B.V.", Telefoonnummer = "040-6119338", Adres = "Hobbemastraat 63, 1071 XZ Amsterdam"},
            new(){Naam = "Daimler Fleet Management", Telefoonnummer = "020-8974651", Adres = "Grote Markt 17, 6211 CJ Maastricht"},
            new(){Naam = "Financial Lease Apeldoorn", Telefoonnummer = "010-0313928", Adres = "Hoofdstraat 99, 7311 KP Apeldoorn"},
            new(){Naam = "Financiele Lease Nederland BV", Telefoonnummer = "040-8624695", Adres = "Huygensstraat 31, 1077 CC Amsterdam"},
            new(){Naam = "Fred Janssen Autogroep", Telefoonnummer = "0414-395804", Adres = "Burgemeesterplein 8, 6813 BP Arnhem"},
            new(){Naam = "H4 Car Lease", Telefoonnummer = "0326-588702", Adres = "Kerkstraat 72, 4811 XC Breda"},
            new(){Naam = "Interlease & Rent BV", Telefoonnummer = "042-2519823", Adres = "Anna Paulownastraat 120, 2518 BH Den Haag"},
            new(){Naam = "KeyCar B.V.", Telefoonnummer = "040-6418749", Adres = "Mauritsweg 55, 3012 JR Rotterdam"},
            new(){Naam = "Koolen Auto's BV", Telefoonnummer = "047-4012366", Adres = "Oranjestraat 10, 9717 GL Groningen"},
            new(){Naam = "Lease2Move B.V.", Telefoonnummer = "030-5212427", Adres = "Steenstraat 88, 6811 JN Arnhem"},
            new(){Naam = "LeaseBijtellingVrij.nl", Telefoonnummer = "040-9124884", Adres = "Maliebaan 14, 3581 CR Utrecht"},
            new(){Naam = "LeaseLinq", Telefoonnummer = "038-0114481", Adres = "Oudegracht 123, 3511 AE Utrecht"},
            new(){Naam = "LeaseOnline", Telefoonnummer = "030-9423214", Adres = "Dorpsstraat 7, 3451 LM Vleuten"},
            new(){Naam = "LeaseParcours.nl", Telefoonnummer = "030-3216771", Adres = "Laan van Meerdervoort 56, 2517 AN Den Haag"},
            new(){Naam = "LeasePlan Nederland N.V.", Telefoonnummer = "016-2812210", Adres = "Stationsweg 44, 5611 AA Eindhoven"},
            new(){Naam = "LeaseRoute B.V.", Telefoonnummer = "047-1725195", Adres = "Oosterpark 33, 1091 AC Amsterdam"},
            new(){Naam = "Leasevrij.nl", Telefoonnummer = "040-0724829", Adres = "Beatrixstraat 17, 2514 JB Den Haag"},
            new(){Naam = "Lexus Enschede", Telefoonnummer = "010-3623743", Adres = "Van Goghstraat 24, 7521 AG Enschede"},
            new(){Naam = "Middelbeek Lease", Telefoonnummer = "0418-314291", Adres = "Kerkplein 8, 3012 CJ Rotterdam"},
            new(){Naam = "Omni Lease B.V.", Telefoonnummer = "010-3023485", Adres = "Burgemeesterstraat 11, 6211 HB Maastricht"},
            new(){Naam = "OnlineAutoLeasen.nl  |  DBL Lease & Finance", Telefoonnummer = "010-9514761", Adres = "Hoogstraat 5, 3011 PA Rotterdam"},
            new(){Naam = "Oxonia Lease", Telefoonnummer = "020-7711730", Adres = "Marktplein 25, 6811 GJ Arnhem"},
            new(){Naam = "Releasecompany", Telefoonnummer = "0437-834087", Adres = "Vijzelstraat 77, 1017 HG Amsterdam"},
            new(){Naam = "Shortlease Auto Nederland", Telefoonnummer = "010-5623223", Adres = "Weerdsingel 44, 3512 NK Utrecht"},
            new(){Naam = "Supershortlease.nl", Telefoonnummer = "033-1012894", Adres = "Gasthuisstraat 66, 5611 BL Eindhoven"},
            new(){Naam = "Terberg Leasing B.V.", Telefoonnummer = "030-6865912", Adres = "Houtstraat 29, 6511 JN Nijmegen"},
            new(){Naam = "That's Lease", Telefoonnummer = "040-4820473", Adres = "Damstraat 14, 1012 JL Amsterdam"},
            new(){Naam = "TopSportLease", Telefoonnummer = "010-5824114", Adres = "Gravenstraat 8, 9712 LN Groningen"},
            new(){Naam = "Total Car Lease B.V.", Telefoonnummer = "040-2121275", Adres = "Zuiderdiep 101, 9711 HD Groningen"},
            new(){Naam = "Vallei Autolease B.V.", Telefoonnummer = "020-2915476", Adres = "Markt 3, 4811 XR Breda"},
            new(){Naam = "Van Renselaar Cars", Telefoonnummer = "010-6713542", Adres = "Keizersgracht 155, 1015 CZ Amsterdam"},
            new(){Naam = "Vemo Lease BV", Telefoonnummer = "028-8422529", Adres = "Kromme Elleboog 21, 9712 BK Groningen"},
            new(){Naam = "Verkerk Lease", Telefoonnummer = "030-9953461", Adres = "Oudenoord 210, 3513 EX Utrecht"},
            new(){Naam = "Voorraadlease Kiezen & Rijden", Telefoonnummer = "0121-947473", Adres = "Brink 55, 7411 BV Deventer"},
            new(){Naam = "Zuidlease B.V.", Telefoonnummer = "0318-305750", Adres = "Voorstraat 33, 3512 AJ Utrecht"},
        };

        context.LeaseBedrijven.AddRange(leaseBedrijvenList);
        context.SaveChanges();
    }
}