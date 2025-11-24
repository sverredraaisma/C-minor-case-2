using System.Text;
using GarageJolusv.AutoAdministratieService.Controllers;
using GarageJolusv.AutoAdministratieService.Models;
using GarageJolusv.AutoAdministratieService.Publishers;
using GarageJolusv.AutoAdministratieService.Repositories;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Commands.Onderhoudsopdracht;
using Moq;

namespace GarageJolusv.AutoAdministratieService.Test.Controllers;

public class AutoControllerTests
{
    private readonly Mock<IAutoRepository> _autoRepositoryMock = new();
    private readonly Mock<IOnderhoudsopdrachtPublisher> _publisherMock = new();
    
    [Fact]
    public void GetAutosOpTerrein_ShouldReturnListOfAutosFromRepository()
    {
        // Arrange
        var listOfAutos = new List<Auto>();
        _autoRepositoryMock.Setup(ar => ar.GetAutosOpTerrein()).Returns(listOfAutos);
        var sut = new AutoController(_autoRepositoryMock.Object, _publisherMock.Object);
        
        // Act
        var result = sut.GetAutosOpTerrein();
        
        // Assert
        Assert.Equal(listOfAutos, result);
    }

    [Fact]
    public async Task CreateOnderhoudsopdracht_ShouldRespondWithError_WhenModelStateIsNotValid()
    {
        // Arrange
        var command = new CreateOnderhoudsopdracht
        {
            Kilometerstand = 123,
            NaamEigenaar = "Luuk",
            Kenteken = new StringBuilder().Append('a', 21).ToString()
        };
        var sut = new AutoController(_autoRepositoryMock.Object, _publisherMock.Object);
        sut.ModelState.AddModelError("Kenteken", "Kenteken is ongeldig.");
        
        // Act
        var result = await sut.CreateOnderhoudsopdracht(command);
        
        // Assert
        Assert.Equal("Verzoek is ongeldig.", result.Message);
        Assert.Equal(false, result.Success);
    }

    [Fact]
    public async Task CreateOnderhoudsopdracht_ShouldAddAuto_WhenAutoWithKentekenIsNotFound()
    {
        // Arrange
        var command = new CreateOnderhoudsopdracht
        {
            Kilometerstand = 123,
            NaamEigenaar = "Luuk",
            Kenteken = "123456789"
        };
        var sut = new AutoController(_autoRepositoryMock.Object, _publisherMock.Object);
        _autoRepositoryMock.Setup(ar => ar.GetAutoByKenteken(command.Kenteken)).Returns((Auto?)null);
        
        // Act
        var result = await sut.CreateOnderhoudsopdracht(command);
        
        // Assert
        Assert.Equal("Nieuwe auto geregistreerd", result.Message);
        Assert.Equal(true, result.Success);
        
        _autoRepositoryMock.Verify(ar => ar.AddAuto(It.Is<Auto>(a => a.Kenteken == command.Kenteken)), Times.Once);
    }

    [Fact]
    public async Task CreateOnderhoudsopdracht_ShouldAddAuto_WhenAutoWithKentekenDoesNotMatchOwner()
    {
        // Arrange
        var command = new CreateOnderhoudsopdracht
        {
            Kilometerstand = 123,
            NaamEigenaar = "Luuk",
            Kenteken = "123456789"
        };
        var sut = new AutoController(_autoRepositoryMock.Object, _publisherMock.Object);
        _autoRepositoryMock.Setup(ar => ar.GetAutoByKenteken(command.Kenteken))
            .Returns(new Auto
            {
                Kenteken = "123456789",
                NaamEigenaar = "Sverre"
            });
        
        // Act
        var result = await sut.CreateOnderhoudsopdracht(command);
        
        // Assert
        Assert.Equal("Nieuwe auto geregistreerd", result.Message);
        Assert.Equal(true, result.Success);
        
        _autoRepositoryMock.Verify(ar => ar.AddAuto(It.Is<Auto>(a => a.Kenteken == command.Kenteken)), Times.Once);
    }

    [Fact]
    public async Task CreateOnderhoudsopdracht_ShouldNotAddAuto_WhenAutoWithKentekenDoesMatchOwner()
    {
        // Arrange
        var command = new CreateOnderhoudsopdracht
        {
            Kilometerstand = 123,
            NaamEigenaar = "Luuk",
            Kenteken = "123456789"
        };
        var sut = new AutoController(_autoRepositoryMock.Object, _publisherMock.Object);
        _autoRepositoryMock.Setup(ar => ar.GetAutoByKenteken(command.Kenteken))
            .Returns(new Auto
            {
                Kenteken = "123456789",
                NaamEigenaar = "Luuk"
            });
        
        // Act
        var result = await sut.CreateOnderhoudsopdracht(command);
        
        // Assert
        Assert.Equal("Bestaande auto gekoppeld", result.Message);
        Assert.Equal(true, result.Success);
        
        _autoRepositoryMock.Verify(ar => ar.AddAuto(It.IsAny<Auto>()), Times.Never());
    }

    [Fact]
    public async Task CreateOnderhoudsopdracht_ShouldPublishEvent_WhenSuccessful()
    {
        // Arrange
        var command = new CreateOnderhoudsopdracht
        {
            Kilometerstand = 123,
            NaamEigenaar = "Luuk",
            Kenteken = "123456789"
        };
        var sut = new AutoController(_autoRepositoryMock.Object, _publisherMock.Object);
        var auto = new Auto
        {
            Kenteken = "123456789",
            NaamEigenaar = "Luuk"
        };
        _autoRepositoryMock.Setup(ar => ar.GetAutoByKenteken(command.Kenteken))
            .Returns(auto);
        
        // Act
        var result = await sut.CreateOnderhoudsopdracht(command);
        
        // Assert
        Assert.Equal("Bestaande auto gekoppeld", result.Message);
        Assert.Equal(true, result.Success);
        
        _publisherMock.Verify(p => p.PublishOnderhoudsopdrachtSubmitted(auto, It.Is<Onderhoudsopdracht>(o => o.Kilometerstand == 123)), Times.Once);
    }

    [Fact]
    public async Task CreateOnderhoudsopdracht_ShouldUpdateStatus_WhenSuccessful()
    {
        // Arrange
        var id = Guid.NewGuid();
        var command = new CreateOnderhoudsopdracht
        {
            Kilometerstand = 123,
            NaamEigenaar = "Luuk",
            Kenteken = "123456789"
        };
        var sut = new AutoController(_autoRepositoryMock.Object, _publisherMock.Object);
        var auto = new Auto
        {
            Id = id,
            Kenteken = "123456789",
            NaamEigenaar = "Luuk"
        };
        _autoRepositoryMock.Setup(ar => ar.GetAutoByKenteken(command.Kenteken))
            .Returns(auto);
        
        // Act
        var result = await sut.CreateOnderhoudsopdracht(command);
        
        // Assert
        Assert.Equal("Bestaande auto gekoppeld", result.Message);
        Assert.Equal(true, result.Success);
        
        _autoRepositoryMock.Verify(ar => ar.UpdateAutoStatus(id, AutoStatus.Aangemeld), Times.Once); 
    }
}