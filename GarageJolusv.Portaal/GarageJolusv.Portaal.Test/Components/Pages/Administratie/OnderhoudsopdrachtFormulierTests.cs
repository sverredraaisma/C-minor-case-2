using System.Text;
using Bunit;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Commands.Onderhoudsopdracht;
using GarageJolusv.Portaal.Agents;
using GarageJolusv.Portaal.Components.Pages.Administratie;
using GarageJolusv.Portaal.Models.Administratie;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace GarageJolusv.Portaal.Test.Components.Pages.Administratie;

public class OnderhoudsopdrachtFormulierTests : BunitContext
{
    private readonly Mock<IAutoAdministratieAgent> _mockAutoAdministratieAgent = new();
    
    public OnderhoudsopdrachtFormulierTests()
    {
        Services.AddSingleton(_mockAutoAdministratieAgent.Object);
    }
    
    [Fact]
    public void Submitting_ShouldNotSubmit_WhenFormIsInvalid()
    {
        // Act
        var render = Render<OnderhoudsopdrachtFormulier>();
        render.Find("button[type=\"submit\"]").Click();
        
        // Assert
        _mockAutoAdministratieAgent
            .Verify(
                m => m.CreateOnderhoudsopdracht(It.IsAny<Onderhoudsopdracht>()), 
                Times.Never);
    }
    
    [Fact]
    public void Submitting_ShouldShowKentekenRequiredError_WhenKentekenFieldIsEmpty()
    {
        // Arrange
        var render = Render<OnderhoudsopdrachtFormulier>();
        
        // Act
        render.Find(".kenteken-input input").Change("");
        render.Find("button[type=\"submit\"]").Click();
        
        // Assert
        Assert.Contains("Het kenteken is verplicht.", render.Find(".kenteken-input").InnerHtml);
    }
    
    [Fact]
    public void Submitting_ShouldShowKentekenMaxLengthError_WhenKentekenFieldIsTooLong()
    {
        // Arrange
        var render = Render<OnderhoudsopdrachtFormulier>();
        
        // Act
        render.Find(".kenteken-input input").Change(new StringBuilder().Append('a', 21).ToString());
        render.Find("button[type=\"submit\"]").Click();
        
        // Assert
        Assert.Contains("Het kenteken mag niet langer zijn dan 20 tekens.", render.Find(".kenteken-input").InnerHtml);
    }
    
    [Fact]
    public void Submitting_ShouldShowEigenaarRequiredError_WhenEigenaarFieldIsEmpty()
    {
        // Arrange
        var render = Render<OnderhoudsopdrachtFormulier>();
        
        // Act
        render.Find(".eigenaar-input input").Change("");
        render.Find("button[type=\"submit\"]").Click();
        
        // Assert
        Assert.Contains("De naam van de eigenaar is verplicht.", render.Find(".eigenaar-input").InnerHtml);
    }
    
    [Fact]
    public void Submitting_ShouldShowEigenaarMaxLengthError_WhenEigenaarFieldIsTooLong()
    {
        // Arrange
        var render = Render<OnderhoudsopdrachtFormulier>();
        
        // Act
        render.Find(".eigenaar-input input").Change(new StringBuilder().Append('a', 201).ToString());
        render.Find("button[type=\"submit\"]").Click();
        
        // Assert
        Assert.Contains("De naam van de eigenaar mag niet langer zijn dan 200 tekens.", render.Find(".eigenaar-input").InnerHtml);
    }
    
    [Fact]
    public void Submitting_ShouldShowKilometerstandRangeError_WhenKilometerstandBelow0()
    {
        // Arrange
        var render = Render<OnderhoudsopdrachtFormulier>();
        
        // Act
        render.Find(".kilometerstand-input input").Change(-1);
        render.Find("button[type=\"submit\"]").Click();
        
        // Assert
        Assert.Contains("De kilometerstand moet groter zijn dan 0.", render.Find(".kilometerstand-input").InnerHtml);
    }
    
    [Fact]
    public void Submitting_ShouldSubmit_WhenFormIsValid()
    {
        // Arrange
        var render = Render<OnderhoudsopdrachtFormulier>();
        _mockAutoAdministratieAgent.Setup(m => m.CreateOnderhoudsopdracht(It.IsAny<Onderhoudsopdracht>()))
            .ReturnsAsync(new CreateOnderhoudsopdrachtResponse
            {
                Message = "Opdracht is aangemaakt",
                Success = true
            });
        
        // Act
        render.Find(".kenteken-input input").Change("123456789");
        render.Find(".eigenaar-input input").Change("<NAME>");
        render.Find(".kilometerstand-input input").Change(123456);
        
        render.Find("button[type=\"submit\"]").Click();
        
        // Assert
        _mockAutoAdministratieAgent
            .Verify(m => m.CreateOnderhoudsopdracht(
                It.Is<Onderhoudsopdracht>(opdracht =>
                    opdracht.Kenteken == "123456789" &&
                    opdracht.NaamEigenaar == "<NAME>"
                )), Times.Once);
    }
    
    [Fact]
    public void Submitting_ShouldDisplayResponse_WhenResponseIsReceived()
    {
        // Arrange
        var render = Render<OnderhoudsopdrachtFormulier>();
        _mockAutoAdministratieAgent.Setup(m => m.CreateOnderhoudsopdracht(It.IsAny<Onderhoudsopdracht>()))
            .ReturnsAsync(new CreateOnderhoudsopdrachtResponse
            {
                Message = "Opdracht is aangemaakt",
                Success = true
            });
        
        // Act
        render.Find(".kenteken-input input").Change("123456789");
        render.Find(".eigenaar-input input").Change("<NAME>");
        render.Find(".kilometerstand-input input").Change(123456);
        
        render.Find("button[type=\"submit\"]").Click();
        
        // Assert
        Assert.Contains("Opdracht is aangemaakt", render.Find(".result-message").InnerHtml);
    }
}