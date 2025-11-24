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
                new(){Id = Guid.NewGuid(), NaamEigenaar = "Name", Kenteken = "123456789", Status = AutoStatus.Aangemeld}
            });
        
        // Act
        var render = Render<AutosOpTerreinPage>();
        
        // Assert
        Assert.Single(render.FindAll("table tbody tr"));
        Assert.Contains("123456789", render.Find("table tbody tr td.auto-kenteken").InnerHtml);
        Assert.Contains("Name", render.Find("table tbody tr td.auto-eigenaar").InnerHtml);
        Assert.Contains("Aangemeld", render.Find("table tbody tr td.auto-status").InnerHtml);
    }
    
    [Fact]
    public void AutosOpTerreinPage_ShouldRenderMultipleAutos_WhenAgentReturnsMultiple()
    {
        // Arrange
        _mockAutoAdministratieAgent.Setup(m => m.GetAllAutosOpTerrein())
            .ReturnsAsync(new List<Auto>
            {
                new(){Id = Guid.NewGuid(), NaamEigenaar = "Name", Kenteken = "123456789", Status = AutoStatus.Aangemeld},
                new(){Id = Guid.NewGuid(), NaamEigenaar = "Name2", Kenteken = "987654321", Status = AutoStatus.Aangemeld}
            });
        
        // Act
        var render = Render<AutosOpTerreinPage>();
        
        // Assert
        Assert.Equal(2 ,render.FindAll("table tbody tr").Count);
    }
}