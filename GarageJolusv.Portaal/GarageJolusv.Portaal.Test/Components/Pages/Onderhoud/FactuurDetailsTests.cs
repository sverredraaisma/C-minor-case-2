using System.Globalization;
using Bunit;
using GarageJolusv.Portaal.Agents;
using GarageJolusv.Portaal.Components.Pages.Onderhoud;
using GarageJolusv.Portaal.Models.Onderhoud;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace GarageJolusv.Portaal.Test.Components.Pages.Onderhoud;

public class FactuurDetailsTests : TestContext
{
    private readonly Mock<IOnderhoudAgent> _onderhoudAgentMock = new();

    public FactuurDetailsTests()
    {
        Services.AddSingleton(_onderhoudAgentMock.Object);
    }

        
    [Fact]
    public void Should_Display_Eigenaar_Details()
    {
        var werkzaamheidId = Guid.NewGuid();
        _onderhoudAgentMock
            .Setup(x => x.GetOnderhoudsopdrachtAsync(It.IsAny<Guid>()))
            .ReturnsAsync(
                new Onderhoudsopdracht()
                {
                    Id = 0,
                    AutoId = Guid.NewGuid(),
                    Kenteken = "AA-123-BB",
                    NaamEigenaar = "John Doe",
                    Kilometerstand = 50000,
                    Status = "NietGestart",
                    Telefoonnummer = "0611733135",
                    Merk = "Volvo",
                    Type = "Eend",
                    MotorType = "Benzine",
                    Onderhoudsomschrijving = "Brandende geur bij opstart",
                    IsApkKeuring = false,
                    MonteurKilometerstand = 2000
                });
        
        _onderhoudAgentMock
            .Setup(x => x.GetAllWerkzaamhedenAsync())
            .ReturnsAsync([
                new Werkzaamheid
                {
                    Id = werkzaamheidId,
                    Naam = "Olie verversen",
                    Prijs = 49.99m,
                    PerUur = true
                }
            ]);

        // Act
        var cut = Render<FactuurDetails>(parameters => parameters
            .Add(p => p.AutoId, Guid.NewGuid().ToString())
        );

        // Assert
        cut.Find(".naam-eigenaar").MarkupMatches("<p class=\"form-control-plaintext naam-eigenaar\">John Doe</p>");
        cut.Find(".telefoonnummer-eigenaar").MarkupMatches("<p class=\"form-control-plaintext telefoonnummer-eigenaar\">0611733135</p>");
    }
    
    [Fact]
    public void Should_Display_CorrectSum()
    {
        var original = CultureInfo.DefaultThreadCurrentCulture;
        CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("nl-NL");
        var werkzaamheidId = Guid.NewGuid();
        _onderhoudAgentMock
            .Setup(x => x.GetOnderhoudsopdrachtAsync(It.IsAny<Guid>()))
            .ReturnsAsync(
                new Onderhoudsopdracht()
                {
                    Id = 0,
                    AutoId = Guid.NewGuid(),
                    Kenteken = "AA-123-BB",
                    NaamEigenaar = "John Doe",
                    Kilometerstand = 50000,
                    Status = "NietGestart",
                    Telefoonnummer = "0611733135",
                    Merk = "Volvo",
                    Type = "Eend",
                    MotorType = "Benzine",
                    Onderhoudsomschrijving = "Brandende geur bij opstart",
                    IsApkKeuring = false,
                    MonteurKilometerstand = 2000,
                    Werkzaamheden = [          
                        new Werkzaamheid
                    {
                        Id = werkzaamheidId,
                        Naam = "Olie verversen",
                        Prijs = 49.99m,
                        PerUur = true
                    },          
                        new Werkzaamheid
                    {
                        Id = werkzaamheidId,
                        Naam = "Olie verversen",
                        Prijs = 29.99m,
                        PerUur = true
                    }]
                });
        
        _onderhoudAgentMock
            .Setup(x => x.GetAllWerkzaamhedenAsync())
            .ReturnsAsync([
                new Werkzaamheid
                {
                    Id = werkzaamheidId,
                    Naam = "Olie verversen",
                    Prijs = 49.99m,
                    PerUur = true
                }
            ]);

        // Act
        var cut = Render<FactuurDetails>(parameters => parameters
            .Add(p => p.AutoId, Guid.NewGuid().ToString())
        );

        // Assert
        // Expected total = 49.99 + 29.99= 79.98
        var totaal = cut.Find(".totaal-kosten").InnerHtml.Trim();

        Assert.Contains("79,98", totaal);
    }
}