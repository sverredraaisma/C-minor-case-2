using System.Text;
using AngleSharp.Dom;
using Bunit;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Commands.Onderhoudsopdracht;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Models;
using GarageJolusv.Portaal.Agents;
using GarageJolusv.Portaal.Components.Pages.Administratie;
using GarageJolusv.Portaal.Models.Administratie;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace GarageJolusv.Portaal.Test.Components.Pages.Administratie;

public class OnderhoudsopdrachtFormulierTests : BunitContext
{
    private readonly Mock<IAutoAdministratieAgent> _mockAutoAdministratieAgent = new();
    private readonly Mock<ILeaseBedrijfAgent> _mockLeaseBedrijfAgent = new();
    
    public OnderhoudsopdrachtFormulierTests()
    {
        Services.AddSingleton(_mockLeaseBedrijfAgent.Object);
        Services.AddSingleton(_mockAutoAdministratieAgent.Object);
    }
    
    [Fact]
    public void OnderhoudsopdrachtFormulier_ShouldShowLeaseBedrijfOptionsAsDropdownInCorrectOrder()
    {
        // Arrange
        _mockLeaseBedrijfAgent.Setup(m => m.GetAllLeaseBedrijvenAsync())
            .ReturnsAsync(new List<LeaseBedrijf>
            {
                new() { Id = Guid.NewGuid(), Naam = "LeaseBedrijf2", Adres = "adres", Telefoonnummer = "0687654321" },
                new() { Id = Guid.NewGuid(), Naam = "LeaseBedrijf1", Adres = "adres", Telefoonnummer = "0612345678" },
            });
        
        // Act
        var render = Render<OnderhoudsopdrachtFormulier>();
        var options = render.FindAll(".leasebedrijf-input select option");
        
        // Assert
        Assert.Contains("LeaseBedrijf1", options[1].GetInnerText());
        Assert.Contains("LeaseBedrijf2", options[2].GetInnerText());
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
                m => m.CreateOnderhoudsopdrachtAsync(It.IsAny<Onderhoudsopdracht>()), 
                Times.Never);
    }
    
    [Fact]
    public void Submitting_ShouldRequiredErrors_WhenRequiredFieldsAreEmpty()
    {
        // Arrange
        var render = Render<OnderhoudsopdrachtFormulier>();
        
        // Act
        render.Find("button[type=\"submit\"]").Click();
        
        // Assert
        Assert.Contains("Het kenteken is verplicht.", render.Find(".kenteken-input").InnerHtml);
        Assert.Contains("De naam van de eigenaar is verplicht.", render.Find(".eigenaar-input").InnerHtml);
        Assert.Contains("Het telefoonnummer is verplicht.", render.Find(".telefoonnummer-input").InnerHtml);
        Assert.Contains("Het merk is verplicht.", render.Find(".merk-input").InnerHtml);
        Assert.Contains("Het type is verplicht.", render.Find(".type-input").InnerHtml);
        Assert.Contains("Het motor type is verplicht.", render.Find(".motor-type-input").InnerHtml);
        Assert.Contains("De onderhoudsomschrijving is verplicht.", render.Find(".onderhoudsomschrijving-input").InnerHtml);
        Assert.Contains("Het adres is verplicht.", render.Find(".adres-input").InnerHtml);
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
    public void Submitting_ShouldShowTelefoonnummerError_WhenTelefoonnummerNotValid()
    {
        // Arrange
        var render = Render<OnderhoudsopdrachtFormulier>();
        
        // Act
        render.Find(".telefoonnummer-input input").Change("not valid");
        render.Find("button[type=\"submit\"]").Click();
        
        // Assert
        Assert.Contains("Het telefoonnummer is niet geldig.", render.Find(".telefoonnummer-input").InnerHtml);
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
    public void Submitting_ShouldShowMerkMaxLengthError_WhenMerkFieldIsTooLong()
    {
        // Arrange
        var render = Render<OnderhoudsopdrachtFormulier>();
        
        // Act
        render.Find(".merk-input input").Change(new StringBuilder().Append('a', 101).ToString());
        render.Find("button[type=\"submit\"]").Click();
        
        // Assert
        Assert.Contains("Het merk mag niet langer zijn dan 100 tekens.", render.Find(".merk-input").InnerHtml);
    }
    
    [Fact]
    public void Submitting_ShouldShowTypeMaxLengthError_WhenTypeFieldIsTooLong()
    {
        // Arrange
        var render = Render<OnderhoudsopdrachtFormulier>();
        
        // Act
        render.Find(".type-input input").Change(new StringBuilder().Append('a', 101).ToString());
        render.Find("button[type=\"submit\"]").Click();
        
        // Assert
        Assert.Contains("Het type mag niet langer zijn dan 100 tekens.", render.Find(".type-input").InnerHtml);
    }
    
    [Fact]
    public void Submitting_ShouldShowOnderhoudsomschrijvingMaxLengthError_WhenOnderhoudsomschrijvingFieldIsTooLong()
    {
        // Arrange
        var render = Render<OnderhoudsopdrachtFormulier>();
        
        // Act
        render.Find(".onderhoudsomschrijving-input input").Change(new StringBuilder().Append('a', 1001).ToString());
        render.Find("button[type=\"submit\"]").Click();
        
        // Assert
        Assert.Contains("De onderhoudsomschrijving mag niet langer zijn dan 1000 tekens.", render.Find(".onderhoudsomschrijving-input").InnerHtml);
    }
    
    [Fact]
    public void Submitting_ShouldShowAdresMaxLengthError_WhenAdresFieldIsTooLong()
    {
        // Arrange
        var render = Render<OnderhoudsopdrachtFormulier>();
        
        // Act
        render.Find(".adres-input input").Change(new StringBuilder().Append('a', 201).ToString());
        render.Find("button[type=\"submit\"]").Click();
        
        // Assert
        Assert.Contains("Het adres mag niet langer zijn dan 200 tekens.", render.Find(".adres-input").InnerHtml);
    }
    
    [Fact]
    public void Submitting_ShouldSubmit_WhenFormIsValid()
    {
        // Arrange
        var render = Render<OnderhoudsopdrachtFormulier>();
        _mockAutoAdministratieAgent.Setup(m => m.CreateOnderhoudsopdrachtAsync(It.IsAny<Onderhoudsopdracht>()))
            .ReturnsAsync(new CreateOnderhoudsopdrachtResponse
            {
                Message = "Opdracht is aangemaakt",
                Success = true
            });
        
        // Act
        render.Find(".kenteken-input input").Change("123456789");
        render.Find(".eigenaar-input input").Change("<NAME>");
        render.Find(".telefoonnummer-input input").Change("0612345678");
        render.Find(".kilometerstand-input input").Change(123456);
        render.Find(".merk-input input").Change("<MERK>");
        render.Find(".type-input input").Change("<TYPE>");
        render.Find(".motor-type-input select").Change(MotorTypes.Hybride);
        render.Find(".onderhoudsomschrijving-input input").Change("<ONDERHOUDSOMSCHRIJVING>");
        render.Find(".adres-input input").Change("<ADRES>");
        render.Find(".is-apk-keuring-input input").Change(true);
        
        render.Find("button[type=\"submit\"]").Click();
        
        // Assert
        _mockAutoAdministratieAgent
            .Verify(m => m.CreateOnderhoudsopdrachtAsync(
                It.Is<Onderhoudsopdracht>(opdracht =>
                    opdracht.Kenteken == "123456789" &&
                    opdracht.NaamBestuurder == "<NAME>" &&
                    opdracht.Kilometerstand == 123456 &&
                    opdracht.Telefoonnummer == "0612345678" &&
                    opdracht.Merk == "<MERK>" &&
                    opdracht.Type == "<TYPE>" &&
                    opdracht.MotorType == MotorTypes.Hybride &&
                    opdracht.Onderhoudsomschrijving == "<ONDERHOUDSOMSCHRIJVING>" &&
                    opdracht.IsApkKeuring == true
                )), Times.Once);
    }
    
    [Fact]
    public void Submitting_ShouldDisplayResponse_WhenResponseIsReceived()
    {
        // Arrange
        var render = Render<OnderhoudsopdrachtFormulier>();
        _mockAutoAdministratieAgent.Setup(m => m.CreateOnderhoudsopdrachtAsync(It.IsAny<Onderhoudsopdracht>()))
            .ReturnsAsync(new CreateOnderhoudsopdrachtResponse
            {
                Message = "Opdracht is aangemaakt",
                Success = true
            });
        
        // Act
        render.Find(".kenteken-input input").Change("123456789");
        render.Find(".eigenaar-input input").Change("<NAME>");
        render.Find(".telefoonnummer-input input").Change("0612345678");
        render.Find(".kilometerstand-input input").Change(123456);
        render.Find(".merk-input input").Change("<MERK>");
        render.Find(".type-input input").Change("<TYPE>");
        render.Find(".motor-type-input select").Change(MotorTypes.Hybride);
        render.Find(".onderhoudsomschrijving-input input").Change("<ONDERHOUDSOMSCHRIJVING>");
        render.Find(".adres-input input").Change("<ADRES>");
        render.Find(".is-apk-keuring-input input").Change(true);
        
        render.Find("button[type=\"submit\"]").Click();
        
        // Assert
        Assert.Contains("Opdracht is aangemaakt", render.Find(".result-message").InnerHtml);
    }
}