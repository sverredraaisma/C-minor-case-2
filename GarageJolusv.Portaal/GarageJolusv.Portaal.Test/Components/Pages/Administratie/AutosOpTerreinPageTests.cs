using Bunit;
using GarageJolusv.Portaal.Agents;
using GarageJolusv.Portaal.Components.Pages.Administratie;
using GarageJolusv.Portaal.Models.Administratie;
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
        _mockAutoAdministratieAgent.Setup(m => m.GetAllAutosOpTerrein())
            .ReturnsAsync(new List<Auto>
            {
                new()
                {
                    Id = Guid.NewGuid(), 
                    NaamEigenaar = "Name", 
                    Kenteken = "123456789", 
                    Status = AutoStatus.Aangemeld,
                    Telefoonnummer = "0612345678"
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
    }
    
    [Fact]
    public void AutosOpTerreinPage_ShouldRenderMultipleAutos_WhenAgentReturnsMultiple()
    {
        // Arrange
        _mockAutoAdministratieAgent.Setup(m => m.GetAllAutosOpTerrein())
            .ReturnsAsync(new List<Auto>
            {new()
                {
                    Id = Guid.NewGuid(), 
                    NaamEigenaar = "<NAME>", 
                    Kenteken = "123456789", 
                    Status = AutoStatus.Aangemeld,
                    Telefoonnummer = "0612345678"
                },
                new()
                {
                    Id = Guid.NewGuid(), 
                    NaamEigenaar = "<NAME>", 
                    Kenteken = "987654321", 
                    Status = AutoStatus.Aangemeld,
                    Telefoonnummer = "0612345678"
                }
            });
        
        // Act
        var render = Render<AutosOpTerreinPage>();
        
        // Assert
        Assert.Equal(2 ,render.FindAll("table tbody tr").Count);
    }

    [Fact]
    public void AutosOpTerreinPage_ShouldNotShowBestuurderGebeld_WhenStatusIsNotAfgemeld()
    {
        // Arrange
        _mockAutoAdministratieAgent.Setup(m => m.GetAllAutosOpTerrein())
            .ReturnsAsync(new List<Auto>
            {
                new()
                {
                    Id = Guid.NewGuid(), 
                    NaamEigenaar = "<NAME>", 
                    Kenteken = "987654321", 
                    Status = AutoStatus.KlaarGemeld,
                    Telefoonnummer = "0612345678"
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
        _mockAutoAdministratieAgent.Setup(m => m.GetAllAutosOpTerrein())
            .ReturnsAsync(new List<Auto>
            {
                new()
                {
                    Id = Guid.NewGuid(), 
                    NaamEigenaar = "<NAME>", 
                    Kenteken = "987654321", 
                    Status = AutoStatus.KlaarGemeld,
                    Telefoonnummer = "0612345678"
                }
            });
        
        // Act
        var render = Render<AutosOpTerreinPage>();
        
        // Assert
        Assert.Empty(render.FindAll("table tbody tr td.auto-action-buttons button.auto-opgehaald"));
    }

    [Fact]
    public void AutosOpTerreinPage_ShouldShowBestuurderGebeld_WhenStatusIsAfgemeld()
    {
        // Arrange
        _mockAutoAdministratieAgent.Setup(m => m.GetAllAutosOpTerrein())
            .ReturnsAsync(new List<Auto>
            {
                new()
                {
                    Id = Guid.NewGuid(), 
                    NaamEigenaar = "<NAME>", 
                    Kenteken = "987654321", 
                    Status = AutoStatus.Afgemeld,
                    Telefoonnummer = "0612345678"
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
        _mockAutoAdministratieAgent.Setup(m => m.GetAllAutosOpTerrein())
            .ReturnsAsync(new List<Auto>
            {
                new()
                {
                    Id = Guid.NewGuid(), 
                    NaamEigenaar = "<NAME>", 
                    Kenteken = "987654321", 
                    Status = AutoStatus.BestuurderGebeld,
                    Telefoonnummer = "0612345678"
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
        _mockAutoAdministratieAgent.Setup(m => m.GetAllAutosOpTerrein())
            .ReturnsAsync(new List<Auto>
            {
                new()
                {
                    Id = Guid.NewGuid(), 
                    NaamEigenaar = "<NAME>", 
                    Kenteken = "987654321", 
                    Status = AutoStatus.Afgemeld,
                    Telefoonnummer = "0612345678"
                }
            });
        _mockAutoAdministratieAgent
            .Setup(m => m.SetAutoBestuurderGebeld(It.IsAny<Guid>()))
            .ReturnsAsync(true);
        var render = Render<AutosOpTerreinPage>();
        // Act
        render.Find("table tbody tr td.auto-action-buttons button.auto-bestuurder-gebeld").Click();
        
        // Assert
        _mockAutoAdministratieAgent.Verify(
            m => m.SetAutoBestuurderGebeld(It.IsAny<Guid>()), Times.Once);
        Assert.Contains(nameof(AutoStatus.BestuurderGebeld), render.Find("table tbody tr td.auto-status").InnerHtml);
    }
    [Fact]
    public void Opgehaald_ShouldCallAgentAndUpdateStatus_WhenCallSuccessful()
    {
        // Arrange
        _mockAutoAdministratieAgent.Setup(m => m.GetAllAutosOpTerrein())
            .ReturnsAsync(new List<Auto>
            {
                new()
                {
                    Id = Guid.NewGuid(), 
                    NaamEigenaar = "<NAME>", 
                    Kenteken = "987654321", 
                    Status = AutoStatus.BestuurderGebeld,
                    Telefoonnummer = "0612345678"
                }
            });
        _mockAutoAdministratieAgent
            .Setup(m => m.SetAutoOpgehaald(It.IsAny<Guid>()))
            .ReturnsAsync(true);
        var render = Render<AutosOpTerreinPage>();
        
        // Act
        render.Find("table tbody tr td.auto-action-buttons button.auto-opgehaald").Click();

        // Assert
        _mockAutoAdministratieAgent.Verify(
            m => m.SetAutoOpgehaald(It.IsAny<Guid>()), Times.Once);
        Assert.Contains(nameof(AutoStatus.Opgehaald), render.Find("table tbody tr td.auto-status").InnerHtml);
    }
    
    
    [Fact]
    public void BestuurderGebeld_ShouldNotUpdateStatus_WhenCallNotSuccessful()
    {
        // Arrange
        _mockAutoAdministratieAgent.Setup(m => m.GetAllAutosOpTerrein())
            .ReturnsAsync(new List<Auto>
            {
                new()
                {
                    Id = Guid.NewGuid(), 
                    NaamEigenaar = "<NAME>", 
                    Kenteken = "987654321", 
                    Status = AutoStatus.Afgemeld,
                    Telefoonnummer = "0612345678"
                }
            });
        _mockAutoAdministratieAgent
            .Setup(m => m.SetAutoBestuurderGebeld(It.IsAny<Guid>()))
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
        _mockAutoAdministratieAgent.Setup(m => m.GetAllAutosOpTerrein())
            .ReturnsAsync(new List<Auto>
            {
                new()
                {
                    Id = Guid.NewGuid(), 
                    NaamEigenaar = "<NAME>", 
                    Kenteken = "987654321", 
                    Status = AutoStatus.BestuurderGebeld,
                    Telefoonnummer = "0612345678"
                }
            });
        _mockAutoAdministratieAgent
            .Setup(m => m.SetAutoOpgehaald(It.IsAny<Guid>()))
            .ReturnsAsync(false);
        var render = Render<AutosOpTerreinPage>();
        
        // Act
        render.Find("table tbody tr td.auto-action-buttons button.auto-opgehaald").Click();

        // Assert
        Assert.Contains("Er is iets misgegaan.", render.Find("p.alert-danger").InnerHtml);;
        Assert.Contains(nameof(AutoStatus.BestuurderGebeld), render.Find("table tbody tr td.auto-status").InnerHtml);
    }
}