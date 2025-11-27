using Bunit;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Models;
using GarageJolusv.Portaal.Agents;
using GarageJolusv.Portaal.Components.Pages.Administratie;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace GarageJolusv.Portaal.Test.Components.Pages.Administratie;

public class AutosOpTerreinPageTests : BunitContext
{
    private readonly Mock<IAutoAdministratieAgent> _mockAutoAdministratieAgent = new();
    
    public AutosOpTerreinPageTests()
    {
        Services.AddSingleton(_mockAutoAdministratieAgent.Object);
    }

    [Fact]
    public void AutosOpTerreinPage_ShouldRenderOneAuto_WhenAgentReturnsOneAuto()
    {
        // Arrange
        _mockAutoAdministratieAgent.Setup(m => m.GetAllAutosOpTerreinAsync())
            .ReturnsAsync(new List<Auto>
            {
                new()
                {
                    Id = Guid.NewGuid(), 
                    NaamBestuurder = "Name", 
                    Kenteken = "123456789", 
                    Status = AutoStatus.Aangemeld,
                    Telefoonnummer = "0612345678",
                    Adres = "adres",
                    LeaseBedrijf = "LeaseBedrijf"
                }
            });
        
        // Act
        var render = Render<AutosOpTerreinPage>();
        
        // Assert
        Assert.Single(render.FindAll("table tbody tr"));
        Assert.Contains("123456789", render.Find("table tbody tr td.auto-kenteken").InnerHtml);
        Assert.Contains("Name", render.Find("table tbody tr td.auto-eigenaar").InnerHtml);
        Assert.Contains("Aangemeld", render.Find("table tbody tr td.auto-status").InnerHtml);
        Assert.Contains("0612345678", render.Find("table tbody tr td.auto-telefoonnummer").InnerHtml);
        Assert.Contains("adres", render.Find("table tbody tr td.auto-adres").InnerHtml);
        Assert.Contains("LeaseBedrijf", render.Find("table tbody tr td.auto-leasebedrijf").InnerHtml);
    }
    
    [Fact]
    public void AutosOpTerreinPage_ShouldRenderMultipleAutos_WhenAgentReturnsMultiple()
    {
        // Arrange
        _mockAutoAdministratieAgent.Setup(m => m.GetAllAutosOpTerreinAsync())
            .ReturnsAsync(new List<Auto>
            {new()
                {
                    Id = Guid.NewGuid(), 
                    NaamBestuurder = "<NAME>", 
                    Kenteken = "123456789", 
                    Status = AutoStatus.Aangemeld,
                    Telefoonnummer = "0612345678",
                    Adres = "adres"
                },
                new()
                {
                    Id = Guid.NewGuid(), 
                    NaamBestuurder = "<NAME>", 
                    Kenteken = "987654321", 
                    Status = AutoStatus.Aangemeld,
                    Telefoonnummer = "0612345678",
                    Adres = "adres"
                }
            });
        
        // Act
        var render = Render<AutosOpTerreinPage>();
        
        // Assert
        Assert.Equal(2 ,render.FindAll("table tbody tr").Count);
    }

    [Fact]
    public void AutosOpTerreinPage_ShouldRenderNVT_WhenAutoHasNoLeaseBedrijf()
    {
        // Arrange
        _mockAutoAdministratieAgent.Setup(m => m.GetAllAutosOpTerreinAsync())
            .ReturnsAsync(new List<Auto>
            {
                new()
                {
                    Id = Guid.NewGuid(), 
                    NaamBestuurder = "Name", 
                    Kenteken = "123456789", 
                    Status = AutoStatus.Aangemeld,
                    Telefoonnummer = "0612345678",
                    Adres = "adres",
                    LeaseBedrijf = null
                }
            });
        
        // Act
        var render = Render<AutosOpTerreinPage>();
        
        // Assert
        Assert.Contains("Niet van toepassing", render.Find("table tbody tr td.auto-leasebedrijf").InnerHtml);
    }

    [Fact]
    public void AutosOpTerreinPage_ShouldRenderNVT_WhenAutoHasNoActionsPossible()
    {
        // Arrange
        _mockAutoAdministratieAgent.Setup(m => m.GetAllAutosOpTerreinAsync())
            .ReturnsAsync(new List<Auto>
            {
                new()
                {
                    Id = Guid.NewGuid(), 
                    NaamBestuurder = "Name", 
                    Kenteken = "123456789", 
                    Status = AutoStatus.Aangemeld,
                    Telefoonnummer = "0612345678",
                    Adres = "adres",
                    LeaseBedrijf = null
                }
            });
        
        // Act
        var render = Render<AutosOpTerreinPage>();
        
        // Assert
        Assert.Contains("Geen actie mogelijk momenteel", render.Find("table tbody tr td.auto-action-buttons").InnerHtml);
    }

    [Fact]
    public void AutosOpTerreinPage_ShouldNotShowBestuurderGebeld_WhenStatusIsNotAfgemeld()
    {
        // Arrange
        _mockAutoAdministratieAgent.Setup(m => m.GetAllAutosOpTerreinAsync())
            .ReturnsAsync(new List<Auto>
            {
                new()
                {
                    Id = Guid.NewGuid(), 
                    NaamBestuurder = "<NAME>", 
                    Kenteken = "987654321", 
                    Status = AutoStatus.KlaarGemeld,
                    Telefoonnummer = "0612345678",
                    Adres = "adres"
                }
            });
        
        // Act
        var render = Render<AutosOpTerreinPage>();
        
        // Assert
        Assert.Empty(render.FindAll("table tbody tr td.auto-action-buttons button.auto-bestuurder-gebeld"));
    }
    
    [Fact]
    public void AutosOpTerreinPage_ShouldNotShowOpgehaald_WhenStatusIsNotBestuurderGebeld()
    {
        // Arrange
        _mockAutoAdministratieAgent.Setup(m => m.GetAllAutosOpTerreinAsync())
            .ReturnsAsync(new List<Auto>
            {
                new()
                {
                    Id = Guid.NewGuid(), 
                    NaamBestuurder = "<NAME>", 
                    Kenteken = "987654321", 
                    Status = AutoStatus.KlaarGemeld,
                    Telefoonnummer = "0612345678",
                    Adres = "adres"
                }
            });
        
        // Act
        var render = Render<AutosOpTerreinPage>();
        
        // Assert
        Assert.Empty(render.FindAll("table tbody tr td.auto-action-buttons button.auto-opgehaald"));
    }
    
    [Fact]
    public void AutosOpTerreinPage_ShouldNotShowSteekproefUitgevoerd_WhenStatusIsNotInSteekProef()
    {
        // Arrange
        _mockAutoAdministratieAgent.Setup(m => m.GetAllAutosOpTerreinAsync())
            .ReturnsAsync(new List<Auto>
            {
                new()
                {
                    Id = Guid.NewGuid(), 
                    NaamBestuurder = "<NAME>", 
                    Kenteken = "987654321", 
                    Status = AutoStatus.KlaarGemeld,
                    Telefoonnummer = "0612345678",
                    Adres = "adres"
                }
            });
        
        // Act
        var render = Render<AutosOpTerreinPage>();
        
        // Assert
        Assert.Empty(render.FindAll("table tbody tr td.auto-action-buttons button.auto-steekproef-uitgevoerd"));
    }

    [Fact]
    public void AutosOpTerreinPage_ShouldShowBestuurderGebeld_WhenStatusIsAfgemeld()
    {
        // Arrange
        _mockAutoAdministratieAgent.Setup(m => m.GetAllAutosOpTerreinAsync())
            .ReturnsAsync(new List<Auto>
            {
                new()
                {
                    Id = Guid.NewGuid(), 
                    NaamBestuurder = "<NAME>", 
                    Kenteken = "987654321", 
                    Status = AutoStatus.Afgemeld,
                    Telefoonnummer = "0612345678",
                    Adres = "adres"
                }
            });
        
        // Act
        var render = Render<AutosOpTerreinPage>();
        
        // Assert
        Assert.Single(render.FindAll("table tbody tr td.auto-action-buttons button.auto-bestuurder-gebeld"));
    }
    [Fact]
    public void AutosOpTerreinPage_ShouldShowOpgehaald_WhenStatusIsBestuurderGebeld()
    {
        // Arrange
        _mockAutoAdministratieAgent.Setup(m => m.GetAllAutosOpTerreinAsync())
            .ReturnsAsync(new List<Auto>
            {
                new()
                {
                    Id = Guid.NewGuid(), 
                    NaamBestuurder = "<NAME>", 
                    Kenteken = "987654321", 
                    Status = AutoStatus.BestuurderGebeld,
                    Telefoonnummer = "0612345678",
                    Adres = "adres"
                }
            });
        
        // Act
        var render = Render<AutosOpTerreinPage>();
        
        // Assert
        Assert.Single(render.FindAll("table tbody tr td.auto-action-buttons button.auto-opgehaald"));
    }

    [Fact]
    public void BestuurderGebeld_ShouldCallAgentAndUpdateStatus_WhenCallSuccessful()
    {
        // Arrange
        _mockAutoAdministratieAgent.Setup(m => m.GetAllAutosOpTerreinAsync())
            .ReturnsAsync(new List<Auto>
            {
                new()
                {
                    Id = Guid.NewGuid(), 
                    NaamBestuurder = "<NAME>", 
                    Kenteken = "987654321", 
                    Status = AutoStatus.Afgemeld,
                    Telefoonnummer = "0612345678",
                    Adres = "adres"
                }
            });
        _mockAutoAdministratieAgent
            .Setup(m => m.SetAutoBestuurderGebeldAsync(It.IsAny<Guid>()))
            .ReturnsAsync(true);
        var render = Render<AutosOpTerreinPage>();
        // Act
        render.Find("table tbody tr td.auto-action-buttons button.auto-bestuurder-gebeld").Click();
        
        // Assert
        _mockAutoAdministratieAgent.Verify(
            m => m.SetAutoBestuurderGebeldAsync(It.IsAny<Guid>()), Times.Once);
        Assert.Contains(nameof(AutoStatus.BestuurderGebeld), render.Find("table tbody tr td.auto-status").InnerHtml);
    }
    
    [Fact]
    public void Opgehaald_ShouldCallAgentAndUpdateStatus_WhenCallSuccessful()
    {
        // Arrange
        _mockAutoAdministratieAgent.Setup(m => m.GetAllAutosOpTerreinAsync())
            .ReturnsAsync(new List<Auto>
            {
                new()
                {
                    Id = Guid.NewGuid(), 
                    NaamBestuurder = "<NAME>", 
                    Kenteken = "987654321", 
                    Status = AutoStatus.BestuurderGebeld,
                    Telefoonnummer = "0612345678",
                    Adres = "adres"
                }
            });
        _mockAutoAdministratieAgent
            .Setup(m => m.SetAutoOpgehaaldAsync(It.IsAny<Guid>()))
            .ReturnsAsync(true);
        var render = Render<AutosOpTerreinPage>();
        
        // Act
        render.Find("table tbody tr td.auto-action-buttons button.auto-opgehaald").Click();

        // Assert
        _mockAutoAdministratieAgent.Verify(
            m => m.SetAutoOpgehaaldAsync(It.IsAny<Guid>()), Times.Once);
        Assert.Contains(nameof(AutoStatus.Opgehaald), render.Find("table tbody tr td.auto-status").InnerHtml);
    }
    
    [Fact]
    public void SteekproefUitgevoerd_ShouldCallAgentAndUpdateStatus_WhenCallSuccessful()
    {
        // Arrange
        _mockAutoAdministratieAgent.Setup(m => m.GetAllAutosOpTerreinAsync())
            .ReturnsAsync(new List<Auto>
            {
                new()
                {
                    Id = Guid.NewGuid(), 
                    NaamBestuurder = "<NAME>", 
                    Kenteken = "987654321", 
                    Status = AutoStatus.InSteekProef,
                    Telefoonnummer = "0612345678",
                    Adres = "adres"
                }
            });
        _mockAutoAdministratieAgent
            .Setup(m => m.SetSteekproefUitgevoerdAsync(It.IsAny<Guid>()))
            .ReturnsAsync(true);
        var render = Render<AutosOpTerreinPage>();
        
        // Act
        render.Find("table tbody tr td.auto-action-buttons button.auto-steekproef-uitgevoerd").Click();

        // Assert
        _mockAutoAdministratieAgent.Verify(
            m => m.SetSteekproefUitgevoerdAsync(It.IsAny<Guid>()), Times.Once);
        Assert.Contains(nameof(AutoStatus.Afgemeld), render.Find("table tbody tr td.auto-status").InnerHtml);
    }
    
    [Fact]
    public void BestuurderGebeld_ShouldNotUpdateStatus_WhenCallNotSuccessful()
    {
        // Arrange
        _mockAutoAdministratieAgent.Setup(m => m.GetAllAutosOpTerreinAsync())
            .ReturnsAsync(new List<Auto>
            {
                new()
                {
                    Id = Guid.NewGuid(), 
                    NaamBestuurder = "<NAME>", 
                    Kenteken = "987654321", 
                    Status = AutoStatus.Afgemeld,
                    Telefoonnummer = "0612345678",
                    Adres = "adres"
                }
            });
        _mockAutoAdministratieAgent
            .Setup(m => m.SetAutoBestuurderGebeldAsync(It.IsAny<Guid>()))
            .ReturnsAsync(false);
        var render = Render<AutosOpTerreinPage>();
        // Act
        render.Find("table tbody tr td.auto-action-buttons button.auto-bestuurder-gebeld").Click();
        
        // Assert
        Assert.Contains("Er is iets misgegaan.", render.Find("p.alert-danger").InnerHtml);;
        Assert.Contains(nameof(AutoStatus.Afgemeld), render.Find("table tbody tr td.auto-status").InnerHtml);
    }
    
    [Fact]
    public void Opgehaald_ShouldNotUpdateStatus_WhenCallNotSuccessful()
    {
        // Arrange
        _mockAutoAdministratieAgent.Setup(m => m.GetAllAutosOpTerreinAsync())
            .ReturnsAsync(new List<Auto>
            {
                new()
                {
                    Id = Guid.NewGuid(), 
                    NaamBestuurder = "<NAME>", 
                    Kenteken = "987654321", 
                    Status = AutoStatus.BestuurderGebeld,
                    Telefoonnummer = "0612345678",
                    Adres = "adres"
                }
            });
        _mockAutoAdministratieAgent
            .Setup(m => m.SetAutoOpgehaaldAsync(It.IsAny<Guid>()))
            .ReturnsAsync(false);
        var render = Render<AutosOpTerreinPage>();
        
        // Act
        render.Find("table tbody tr td.auto-action-buttons button.auto-opgehaald").Click();

        // Assert
        Assert.Contains("Er is iets misgegaan.", render.Find("p.alert-danger").InnerHtml);;
        Assert.Contains(nameof(AutoStatus.BestuurderGebeld), render.Find("table tbody tr td.auto-status").InnerHtml);
    }
    
    [Fact]
    public void SteekproefUitgevoerd_ShouldNotUpdateStatus_WhenCallNotSuccessful()
    {
        // Arrange
        _mockAutoAdministratieAgent.Setup(m => m.GetAllAutosOpTerreinAsync())
            .ReturnsAsync(new List<Auto>
            {
                new()
                {
                    Id = Guid.NewGuid(), 
                    NaamBestuurder = "<NAME>", 
                    Kenteken = "987654321", 
                    Status = AutoStatus.InSteekProef,
                    Telefoonnummer = "0612345678",
                    Adres = "adres"
                }
            });
        _mockAutoAdministratieAgent
            .Setup(m => m.SetSteekproefUitgevoerdAsync(It.IsAny<Guid>()))
            .ReturnsAsync(false);
        var render = Render<AutosOpTerreinPage>();
        
        // Act
        render.Find("table tbody tr td.auto-action-buttons button.auto-steekproef-uitgevoerd").Click();

        // Assert
        Assert.Contains("Er is iets misgegaan.", render.Find("p.alert-danger").InnerHtml);;
        Assert.Contains(nameof(AutoStatus.InSteekProef), render.Find("table tbody tr td.auto-status").InnerHtml);
    }
}