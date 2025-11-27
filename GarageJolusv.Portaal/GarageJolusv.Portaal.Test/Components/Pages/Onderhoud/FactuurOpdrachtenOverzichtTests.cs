using System.Globalization;
using Bunit;
using GarageJolusv.Portaal.Agents;
using GarageJolusv.Portaal.Components.Pages.Onderhoud;
using GarageJolusv.Portaal.Models.Onderhoud;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace GarageJolusv.Portaal.Test.Components.Pages.Onderhoud;

public class FactuurOpdrachtenOverzichtTests : TestContext
{
      private readonly Mock<IOnderhoudAgent> _onderhoudAgentMock = new();

    public FactuurOpdrachtenOverzichtTests()
    {
        Services.AddSingleton(_onderhoudAgentMock.Object);
    }

    [Fact]
    public void Component_ShouldDisplayLoadingMessage_WhenOnderhoudsopdrachtenAreNull()
    {
        // Arrange
        _onderhoudAgentMock
            .Setup(x => x.GetAllAfgerondeOnderhoudsopdrachtenAsync())
            .ReturnsAsync((IEnumerable<Onderhoudsopdracht>)null!);

        // Act
        var cut = Render<FactuurOpdrachtenOverzicht>();

        // Assert
        var loadingElement = cut.Find("p > em");
        Assert.Equal("Loading...", loadingElement.TextContent);
    }

    [Fact]
    public void Component_ShouldDisplayLoadingMessage_WhenOnderhoudsopdrachtenAreEmpty()
    {
        // Arrange
        _onderhoudAgentMock
            .Setup(x => x.GetAllAfgerondeOnderhoudsopdrachtenAsync())
            .ReturnsAsync(new List<Onderhoudsopdracht>());

        // Act
        var cut = Render<FactuurOpdrachtenOverzicht>();

        // Assert
        var loadingElement = cut.Find("p > em");
        Assert.Equal("Loading...", loadingElement.TextContent);
    }

    [Fact]
    public async Task Component_ShouldDisplayTable_WhenOnderhoudsopdrachtenAreLoaded()
    {
        // Arrange
        var opdrachten = new List<Onderhoudsopdracht>
        {
            new()
            {
                AutoId = Guid.NewGuid(),
                Kenteken = "AA-123-BB",
                NaamEigenaar = "John Doe",
                Kilometerstand = 50000,
                Telefoonnummer = null,
                Merk = null,
                Type = null,
                MotorType = "",
                Onderhoudsomschrijving = null
            },
            new()
            {
                AutoId = Guid.NewGuid(),
                Kenteken = "CC-456-DD",
                NaamEigenaar = "Jane Smith",
                Kilometerstand = 75000,
                Telefoonnummer = null,
                Merk = null,
                Type = null,
                MotorType = "",
                Onderhoudsomschrijving = null
            }
        };

        _onderhoudAgentMock
            .Setup(x => x.GetAllAfgerondeOnderhoudsopdrachtenAsync())
            .ReturnsAsync(opdrachten);

        // Act
        var cut = Render<FactuurOpdrachtenOverzicht>();
        await cut.InvokeAsync(() => { }); // Wait for OnInitializedAsync

        // Assert
        var table = cut.Find("table");
        Assert.NotNull(table);

        var rows = cut.FindAll("tbody tr");
        Assert.Equal(2, rows.Count);
    }

    [Fact]
    public async Task Component_ShouldDisplayCorrectDataInTable()
    {
        // Arrange
        var original = CultureInfo.DefaultThreadCurrentCulture;
        CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("nl-NL");
        var opdracht = new Onderhoudsopdracht
        {
            AutoId = Guid.NewGuid(),
            Kenteken = "AA-123-BB",
            NaamEigenaar = "John Doe",
            Kilometerstand = 50000,
            Telefoonnummer = "0611876135",
            Merk = "Volvo",
            Type = "Kever",
            MotorType = "Benzine",
            Onderhoudsomschrijving = null,
            Werkzaamheden = [          
                new Werkzaamheid
                {
                    Id = Guid.NewGuid(),
                    Naam = "Olie verversen",
                    Prijs = 49.99m,
                    PerUur = true
                },          
                new Werkzaamheid
                {
                    Id = Guid.NewGuid(),
                    Naam = "Olie verversen",
                    Prijs = 29.99m,
                    PerUur = true
                }],
            UurtariefWerkzaamheden = []
        };

        _onderhoudAgentMock
            .Setup(x => x.GetAllAfgerondeOnderhoudsopdrachtenAsync())
            .ReturnsAsync(new List<Onderhoudsopdracht> { opdracht });

        // Act
        var cut = Render<FactuurOpdrachtenOverzicht>();
        await cut.InvokeAsync(() => { });

        // Assert
        var cells = cut.FindAll("tbody tr td");
        Assert.Equal("AA-123-BB", cells[0].TextContent.Trim());
        Assert.Contains("79,98", cells[1].TextContent.Trim() );
    }
}