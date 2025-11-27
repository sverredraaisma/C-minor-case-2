using Bunit;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Models;
using GarageJolusv.CommunicationModels.OnderhoudService.Commands;
using GarageJolusv.CommunicationModels.OnderhoudService.Models;
using GarageJolusv.Portaal.Agents;
using GarageJolusv.Portaal.Components.Pages.Onderhoud;
using GarageJolusv.Portaal.Models.Onderhoud;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace GarageJolusv.Portaal.Test.Components.Pages.Onderhoud;

public class OnderhoudsopdrachtenOverzichtTests : TestContext
{
    private readonly Mock<IOnderhoudAgent> _onderhoudAgentMock = new();

    public OnderhoudsopdrachtenOverzichtTests()
    {
        Services.AddSingleton(_onderhoudAgentMock.Object);
    }

    [Fact]
    public void Component_ShouldDisplayLoadingMessage_WhenOnderhoudsopdrachtenAreNull()
    {
        // Arrange
        _onderhoudAgentMock
            .Setup(x => x.GetAllOnderhoudsopdrachtenAsync())
            .ReturnsAsync((IEnumerable<Onderhoudsopdracht>)null!);

        // Act
        var cut = Render<OnderhoudsopdrachtenOverzicht>();

        // Assert
        var loadingElement = cut.Find("p > em");
        Assert.Equal("Loading...", loadingElement.TextContent);
    }

    [Fact]
    public void Component_ShouldDisplayLoadingMessage_WhenOnderhoudsopdrachtenAreEmpty()
    {
        // Arrange
        _onderhoudAgentMock
            .Setup(x => x.GetAllOnderhoudsopdrachtenAsync())
            .ReturnsAsync(new List<Onderhoudsopdracht>());

        // Act
        var cut = Render<OnderhoudsopdrachtenOverzicht>();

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
            .Setup(x => x.GetAllOnderhoudsopdrachtenAsync())
            .ReturnsAsync(opdrachten);

        // Act
        var cut = Render<OnderhoudsopdrachtenOverzicht>();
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
            Onderhoudsomschrijving = null
        };

        _onderhoudAgentMock
            .Setup(x => x.GetAllOnderhoudsopdrachtenAsync())
            .ReturnsAsync(new List<Onderhoudsopdracht> { opdracht });

        // Act
        var cut = Render<OnderhoudsopdrachtenOverzicht>();
        await cut.InvokeAsync(() => { });

        // Assert
        var cells = cut.FindAll("tbody tr td");
        Assert.Equal("AA-123-BB", cells[0].TextContent.Trim());
        Assert.Equal("Benzine", cells[1].TextContent.Trim());
        Assert.Equal("Volvo", cells[2].TextContent.Trim());
        Assert.Equal("Kever", cells[3].TextContent.Trim());
    }

    [Fact]
    public async Task Component_ShouldHaveAfrondenButton_ForEachOnderhoudsopdracht()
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
                Status = "InUitvoering",
                Telefoonnummer = null,
                Merk = null,
                Type = null,
                MotorType = "",
                Onderhoudsomschrijving = null
            }
        };

        _onderhoudAgentMock
            .Setup(x => x.GetAllOnderhoudsopdrachtenAsync())
            .ReturnsAsync(opdrachten);

        // Act
        var cut = Render<OnderhoudsopdrachtenOverzicht>();
        await cut.InvokeAsync(() => { });

        // Assert
        var button = cut.Find("button.btn-primary");
        Assert.Equal("Beheer", button.TextContent.Trim());
    }

    
    [Fact]
    public async Task Component_ShouldNotDisplayResultMessage_Initially()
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
                Status = "InUitvoering",
                Telefoonnummer = null,
                Merk = null,
                Type = null,
                MotorType = "",
                Onderhoudsomschrijving = null
            }
        };

        _onderhoudAgentMock
            .Setup(x => x.GetAllOnderhoudsopdrachtenAsync())
            .ReturnsAsync(opdrachten);

        // Act
        var cut = Render<OnderhoudsopdrachtenOverzicht>();
        await cut.InvokeAsync(() => { });

        // Assert
        var resultMessages = cut.FindAll("p.result-message");
        Assert.Empty(resultMessages);
    }

    [Fact]
    public async Task Component_ShouldHaveStartButton_ForEachNietGestartOpdracht()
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
                Status = "NietGestart",
                Telefoonnummer = null,
                Merk = null,
                Type = null,
                MotorType = "",
                Onderhoudsomschrijving = null
            }
        };

        _onderhoudAgentMock
            .Setup(x => x.GetAllOnderhoudsopdrachtenAsync())
            .ReturnsAsync(opdrachten);

        // Act
        var cut = Render<OnderhoudsopdrachtenOverzicht>();
        await cut.InvokeAsync(() => { });

        // Assert
        var button = cut.Find("button.btn-success");
        Assert.Equal("Starten", button.TextContent.Trim());
    }


}
