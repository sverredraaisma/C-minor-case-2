using System.Xml.Linq;
using GarageJolusv.CommunicationModels.OnderhoudService.Events;

namespace GarageJolusv.RdwIntegratie.Services;

public class XmlParsingService: IXmlParsingService
{
    private static readonly XNamespace Xsi = "http://www.w3.org/2001/XMLSchema-instance";
    private static readonly XNamespace Xsd = "http://www.w3.org/2001/XMLSchema";
    private static readonly XNamespace Apk = "http://www.rdw.nl/apk";
    private static readonly XNamespace Rdw = "http://www.rdw.nl";
    private readonly string _kvk = Environment.GetEnvironmentVariable("Kvk") ?? "Kvk";
    private readonly string _garageNaam = Environment.GetEnvironmentVariable("GarageNaam") ?? "naam";
    private readonly string _garagePlaats = Environment.GetEnvironmentVariable("GaragePlaats") ?? "GaragePlaats";
    
    public XDocument BuildXmlKeuringVerzoek(OnderhoudsopdrachtAfgerond eventArg)
    {
        XDocument xmlKeuringVerzoek = new(
            new XDeclaration("1.0", "utf-8", "yes"),
            new XElement("apkKeuringsverzoekRequestMessage",
                new XAttribute(XNamespace.Xmlns + "xsi", Xsi),
                new XAttribute(XNamespace.Xmlns + "xsd", Xsd),
                new XElement(Rdw + "keuringsverzoek",
                    new XAttribute(XNamespace.Xmlns + "apk", Apk),
                    new XAttribute("correlatieId", eventArg.CorrelationId),
                        new XElement(Rdw + "voertuig",
                            new XAttribute("type", "personenauto"),
                            new XElement(Rdw + "kenteken", eventArg.Kenteken),
                            new XElement(Rdw + "kilometerstand", eventArg.Kilometerstand),
                            new XElement(Rdw + "naam", eventArg.NaamEigenaar)),
                        new XElement(Apk + "keuringsdatum", eventArg.Keuringsdatum.ToString("yyyy-MM-dd")),
                        new XElement(Apk + "keuringsinstantie", 
                            new XAttribute("type", "garage"),
                            new XAttribute("kvk", _kvk),
                            new XElement(Apk + "naam", _garageNaam),
                            new XElement(Apk + "plaats", _garagePlaats)
                            )
                       )
                )
        );
        
        return xmlKeuringVerzoek;
    }

    public bool IsSelectedForSteekproef(XDocument xml)
    {
        var value = xml.Descendants(Apk + "steekproef")
            .Select(e => e.Value)
            .FirstOrDefault();
        return value == "ja";
    }
    
}
