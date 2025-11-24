using System.Xml.Linq;
using GarageJolusv.CommunicationModels.OnderhoudService.Events;
using GarageJolusv.RdwIntegratie.Services;


namespace GarageJolusv.RdwIntegratie.Test.Services;

public class XmlParsingServiceTests
{
    [Fact]
    public void BuildKeuringsverzoekXml_ShouldGenerate_WithCorrectRootElement()
    {
        // Arrange
        var onderhoudsOpdrachtEvent = new OnderhoudsopdrachtAfgerond(Guid.NewGuid())
        {
            AutoId = Guid.NewGuid(),
            Kenteken = "BV-01-EG",
            NaamEigenaar = "A. Eigenaar",
            Kilometerstand = 12345,
            Keuringsdatum = new DateTime(2020, 1, 1)
        };
        var sut = new XmlParsingService();
        
        // Act
        var xml = sut.BuildXmlKeuringVerzoek(onderhoudsOpdrachtEvent);

        // Assert
        Assert.NotNull(xml);
        Assert.NotNull(xml.Root);

        XNamespace rdw = "http://www.rdw.nl";

        // Root element
        Assert.Equal("apkKeuringsverzoekRequestMessage", xml.Root!.Name.LocalName);
    }
    
    [Fact]
    public void BuildKeuringsverzoekXml_ShouldGenerate_WithCorrectVoertuigDetails()
    {
        // Arrange
        var onderhoudsOpdrachtEvent = new OnderhoudsopdrachtAfgerond(Guid.NewGuid())
        {
            AutoId = Guid.NewGuid(),
            Kenteken = "BV-01-EG",
            NaamEigenaar = "A. Eigenaar",
            Kilometerstand = 12345,
            Keuringsdatum = new DateTime(2020, 1, 1)
        };
        var sut = new XmlParsingService();
        
        // Act
        var xml = sut.BuildXmlKeuringVerzoek(onderhoudsOpdrachtEvent);

        // Assert
        XNamespace rdw = "http://www.rdw.nl";

        // voertuig
        var verzoek = xml.Root.Element(rdw + "keuringsverzoek");
        var voertuig = verzoek.Element(rdw + "voertuig");
        Assert.NotNull(voertuig);

        Assert.Equal("personenauto", voertuig!.Attribute("type")!.Value);

        Assert.Equal(onderhoudsOpdrachtEvent.Kenteken, voertuig.Element(rdw + "kenteken")!.Value);
        Assert.Equal(onderhoudsOpdrachtEvent.Kilometerstand.ToString(), voertuig.Element(rdw + "kilometerstand")!.Value);
        Assert.Equal(onderhoudsOpdrachtEvent.NaamEigenaar, voertuig.Element(rdw + "naam")!.Value);
    }

    [Fact]
    public void BuildKeuringsverzoekXml_ShouldGenerate_WithCorrectKeuringsInstantieDetails()
    {
        // Arrange
        XNamespace rdw = "http://www.rdw.nl";
        XNamespace apk = "http://www.rdw.nl/apk";
        
        Environment.SetEnvironmentVariable("Kvk", "12345678");
        Environment.SetEnvironmentVariable("GarageNaam", "Test Garage");
        Environment.SetEnvironmentVariable("GaragePlaats", "Amsterdam");

        
        var onderhoudsOpdrachtEvent = new OnderhoudsopdrachtAfgerond(Guid.NewGuid())
        {
            AutoId = Guid.NewGuid(),
            Kenteken = "BV-01-EG",
            NaamEigenaar = "A. Eigenaar",
            Kilometerstand = 12345,
            Keuringsdatum = new DateTime(2020, 1, 1)
        };
        
        var sut = new XmlParsingService();
        
        // Act
        var xml = sut.BuildXmlKeuringVerzoek(onderhoudsOpdrachtEvent);

        // Assert

        
        // voertuig
        var verzoek = xml.Root.Element(rdw + "keuringsverzoek");
        var instantie = verzoek.Element(apk + "keuringsinstantie");
        Assert.NotNull(instantie);

        Assert.Equal("garage", instantie!.Attribute("type")!.Value);
        Assert.Equal("12345678", instantie.Attribute("kvk")!.Value);

        Assert.Equal("Test Garage", instantie.Element(apk + "naam")!.Value);
        Assert.Equal("Amsterdam", instantie.Element(apk + "plaats")!.Value);

    }

    [Fact]
    public void IsSelectedForSteekproef_ShouldReturnTrue_WhenXmlIsSelectedForSteekproef()
    {
        // Arrange
        XNamespace xsi = "http://www.w3.org/2001/XMLSchema-instance";
        XNamespace xsd = "http://www.w3.org/2001/XMLSchema";
        XNamespace apk = "http://www.rdw.nl/apk";
        XNamespace rdw = "http://www.rdw.nl";

        var doc = new XDocument(
            new XDeclaration("1.0", "utf-8", "yes"),

            new XElement("apkKeuringsverzoekResponseMessage",
                new XAttribute(XNamespace.Xmlns + "xsi", xsi),
                new XAttribute(XNamespace.Xmlns + "xsd", xsd),

                new XElement(rdw + "keuringsregistratie",
                    new XAttribute(XNamespace.Xmlns + "apk", apk),
                    new XAttribute("correlatieId", "07ad8f71-b8f6-4931-8e63-5367b9deaa8e"),

                    new XElement(rdw + "kenteken", "BV-01-EG"),
                    new XElement(apk + "keuringsdatum", "2020-01-01"),
                    new XElement(apk + "steekproef", "ja")
                )
            )
        );
        
        var sut = new XmlParsingService();

        // Act
        var result = sut.IsSelectedForSteekproef(doc);
        
        // Assert
        Assert.True(result);
    }
    
    
    [Fact]
    public void IsSelectedForSteekproef_ShouldReturnFalse_WhenXmlIsNotSelectedForSteekproef()
    {
        // Arrange
        XNamespace xsi = "http://www.w3.org/2001/XMLSchema-instance";
        XNamespace xsd = "http://www.w3.org/2001/XMLSchema";
        XNamespace apk = "http://www.rdw.nl/apk";
        XNamespace rdw = "http://www.rdw.nl";

        var doc = new XDocument(
            new XDeclaration("1.0", "utf-8", "yes"),

            new XElement("apkKeuringsverzoekResponseMessage",
                new XAttribute(XNamespace.Xmlns + "xsi", xsi),
                new XAttribute(XNamespace.Xmlns + "xsd", xsd),

                new XElement(rdw + "keuringsregistratie",
                    new XAttribute(XNamespace.Xmlns + "apk", apk),
                    new XAttribute("correlatieId", "07ad8f71-b8f6-4931-8e63-5367b9deaa8e"),

                    new XElement(rdw + "kenteken", "BV-01-EG"),
                    new XElement(apk + "keuringsdatum", "2020-01-01"),
                    new XElement(apk + "steekproef", "nee")
                )
            )
        );
        
        var sut = new XmlParsingService();

        // Act
        var result = sut.IsSelectedForSteekproef(doc);
        
        // Assert
        Assert.False(result);
    }
    
    [Fact]
    public void IsSelectedForSteekproef_ShouldReturnFalse_WhenXmlDoesNotContainAtribute()
    {
        // Arrange
        XNamespace xsi = "http://www.w3.org/2001/XMLSchema-instance";
        XNamespace xsd = "http://www.w3.org/2001/XMLSchema";
        XNamespace apk = "http://www.rdw.nl/apk";
        XNamespace rdw = "http://www.rdw.nl";

        var doc = new XDocument(
            new XDeclaration("1.0", "utf-8", "yes"),

            new XElement("apkKeuringsverzoekResponseMessage",
                new XAttribute(XNamespace.Xmlns + "xsi", xsi),
                new XAttribute(XNamespace.Xmlns + "xsd", xsd),

                new XElement(rdw + "keuringsregistratie",
                    new XAttribute(XNamespace.Xmlns + "apk", apk),
                    new XAttribute("correlatieId", "07ad8f71-b8f6-4931-8e63-5367b9deaa8e"),

                    new XElement(rdw + "kenteken", "BV-01-EG"),
                    new XElement(apk + "keuringsdatum", "2020-01-01")
                )
            )
        );
        
        var sut = new XmlParsingService();

        // Act
        var result = sut.IsSelectedForSteekproef(doc);
        
        // Assert
        Assert.False(result);
    }
}