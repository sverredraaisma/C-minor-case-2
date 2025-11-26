using Bunit;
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
                Kilometerstand = 50000
            },
            new()
            {
                AutoId = Guid.NewGuid(),
                Kenteken = "CC-456-DD",
                NaamEigenaar = "Jane Smith",
                Kilometerstand = 75000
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
            Kilometerstand = 50000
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
        Assert.Equal("John Doe", cells[1].TextContent.Trim());
        Assert.Equal("50000", cells[2].TextContent.Trim());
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
                Kilometerstand = 50000
                ,
                Status = "InUitvoering"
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
        Assert.Equal("Afronden", button.TextContent.Trim());
    }

    [Fact]
     public async Task AfrondenButton_ShouldCallAgent_WhenClicked()
    {
        // Arrange
        var autoId = Guid.NewGuid();
        var opdrachten = new List<Onderhoudsopdracht>
        {
            new()
            {
                AutoId = autoId,
                Kenteken = "AA-123-BB",
                NaamEigenaar = "John Doe",
                Kilometerstand = 50000
                ,
                Status = "InUitvoering"
            }
        };

        _onderhoudAgentMock
            .Setup(x => x.GetAllOnderhoudsopdrachtenAsync())
            .ReturnsAsync(opdrachten);

        _onderhoudAgentMock
            .Setup(x => x.AfrondenOnderhoudsopdrachtAsync(autoId))
            .ReturnsAsync(new Response
            {
                Success = true,
                Message = "Onderhoudsopdracht succesvol afgerond."
            });

        // Act
        var cut = Render<OnderhoudsopdrachtenOverzicht>();
        await cut.InvokeAsync(() => { });

        var button = cut.Find("button.btn-primary");
        button.Click();
        await cut.InvokeAsync(() => { });

        // Assert
        _onderhoudAgentMock.Verify(x => x.AfrondenOnderhoudsopdrachtAsync(autoId), Times.Once);
    }

    [Fact]
    public async Task Component_ShouldDisplaySuccessMessage_WhenAfrondenSucceeds()
    {
        // Arrange
        var autoId = Guid.NewGuid();
        var opdrachten = new List<Onderhoudsopdracht>
        {
            new()
            {
                AutoId = autoId,
                Kenteken = "AA-123-BB",
                NaamEigenaar = "John Doe",
                Kilometerstand = 50000
                ,
                Status = "InUitvoering"
            }
        };

        _onderhoudAgentMock
            .Setup(x => x.GetAllOnderhoudsopdrachtenAsync())
            .ReturnsAsync(opdrachten);

        _onderhoudAgentMock
            .Setup(x => x.AfrondenOnderhoudsopdrachtAsync(autoId))
            .ReturnsAsync(new Response
            {
                Success = true,
                Message = "Onderhoudsopdracht succesvol afgerond."
            });

        // Act
        var cut = Render<OnderhoudsopdrachtenOverzicht>();
        await cut.InvokeAsync(() => { });

        var button = cut.Find("button.btn-primary");
        button.Click();
        await cut.InvokeAsync(() => { });

        // Assert
        var successMessage = cut.Find("p.alert-success");
        Assert.Contains("Onderhoudsopdracht succesvol afgerond", successMessage.TextContent);
    }

    [Fact]
    public async Task Component_ShouldDisplayErrorMessage_WhenAfrondenFails()
    {
        // Arrange
        var autoId = Guid.NewGuid();
        var opdrachten = new List<Onderhoudsopdracht>
        {
            new()
            {
                AutoId = autoId,
                Kenteken = "AA-123-BB",
                NaamEigenaar = "John Doe",
                Kilometerstand = 50000
                ,
                Status = "InUitvoering"
            }
        };

        _onderhoudAgentMock
            .Setup(x => x.GetAllOnderhoudsopdrachtenAsync())
            .ReturnsAsync(opdrachten);

        _onderhoudAgentMock
            .Setup(x => x.AfrondenOnderhoudsopdrachtAsync(autoId))
            .ReturnsAsync(new Response
            {
                Success = false,
                Message = "Fout bij het afronden van de onderhoudsopdracht."
            });

        // Act
        var cut = Render<OnderhoudsopdrachtenOverzicht>();
        await cut.InvokeAsync(() => { });

        var button = cut.Find("button.btn-primary");
        button.Click();
        await cut.InvokeAsync(() => { });

        // Assert
        var errorMessage = cut.Find("p.alert-danger");
        Assert.Contains("Fout bij het afronden van de onderhoudsopdracht", errorMessage.TextContent);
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
                Kilometerstand = 50000
                ,
                Status = "InUitvoering"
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
                Status = "NietGestart"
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

    [Fact]
    public async Task StartButton_ShouldShowModal_WhenClicked()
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
                Status = "NietGestart"
            }
        };

        _onderhoudAgentMock
            .Setup(x => x.GetAllOnderhoudsopdrachtenAsync())
            .ReturnsAsync(opdrachten);

        // Act
        var cut = Render<OnderhoudsopdrachtenOverzicht>();
        await cut.InvokeAsync(() => { });

        var button = cut.Find("button.btn-success");
        button.Click();

        // Assert
        var modal = cut.Find("div.modal");
        Assert.NotNull(modal);
    }

    [Fact]
    public async Task StartenFlow_ShouldCallAgentAndDisplaySuccessMessage()
    {
        // Arrange
        var autoId = Guid.NewGuid();
        var opdrachten = new List<Onderhoudsopdracht>
        {
            new()
            {
                AutoId = autoId,
                Kenteken = "AA-123-BB",
                NaamEigenaar = "John Doe",
                Kilometerstand = 50000,
                Status = "NietGestart"
            }
        };

        _onderhoudAgentMock
            .Setup(x => x.GetAllOnderhoudsopdrachtenAsync())
            .ReturnsAsync(opdrachten);

        _onderhoudAgentMock
            .Setup(x => x.StartenOnderhoudsopdrachtAsync(autoId, It.IsAny<uint>()))
            .ReturnsAsync(new Response
            {
                Success = true,
                Message = "Onderhoudsopdracht gestart."
            });

        // Act
        var cut = Render<OnderhoudsopdrachtenOverzicht>();
        await cut.InvokeAsync(() => { });

        var button = cut.Find("button.btn-success");
        button.Click();
        await cut.InvokeAsync(() => { });

        var input = cut.Find("#kilometerstand");
        input.Change("12345");

        var submit = cut.Find("div.modal-content button[type='submit']");
        submit.Click();
        await cut.InvokeAsync(() => { });

        // Assert
        _onderhoudAgentMock.Verify(x => x.StartenOnderhoudsopdrachtAsync(autoId, 12345u), Times.Once);

        var successMessage = cut.Find("p.alert-success");
        Assert.Contains("Onderhoudsopdracht gestart", successMessage.TextContent);
    }

    [Fact]
    public async Task StartenFlow_ShouldDisplayErrorMessage_WhenStartFails()
    {
        // Arrange
        var autoId = Guid.NewGuid();
        var opdrachten = new List<Onderhoudsopdracht>
        {
            new()
            {
                AutoId = autoId,
                Kenteken = "AA-123-BB",
                NaamEigenaar = "John Doe",
                Kilometerstand = 50000,
                Status = "NietGestart"
            }
        };

        _onderhoudAgentMock
            .Setup(x => x.GetAllOnderhoudsopdrachtenAsync())
            .ReturnsAsync(opdrachten);

        _onderhoudAgentMock  
            .Setup(x => x.StartenOnderhoudsopdrachtAsync(autoId, It.IsAny<uint>()))
            .ReturnsAsync(new Response
            {
                Success = false,
                Message = "Fout bij het starten van de onderhoudsopdracht."
            });

        // Act
        var cut = Render<OnderhoudsopdrachtenOverzicht>();
        await cut.InvokeAsync(() => { });

        var button = cut.Find("button.btn-success");
        button.Click();
        await cut.InvokeAsync(() => { });

        var input = cut.Find("#kilometerstand");
        input.Change("54321");

        var submit = cut.Find("div.modal-content button[type='submit']");
        submit.Click();
        await cut.InvokeAsync(() => { });

        // Assert
        var errorMessage = cut.Find("p.alert-danger");
        Assert.Contains("Fout bij het starten van de onderhoudsopdracht", errorMessage.TextContent);
    }
}
