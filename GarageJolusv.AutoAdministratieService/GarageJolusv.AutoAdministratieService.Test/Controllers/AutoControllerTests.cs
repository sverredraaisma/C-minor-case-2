using System.Text;
using GarageJolusv.AutoAdministratieService.Controllers;
using GarageJolusv.AutoAdministratieService.Publishers;
using GarageJolusv.AutoAdministratieService.Repositories;
using GarageJolusv.AutoAdministratieService.Services;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Commands.Onderhoudsopdracht;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Models;
using Moq;
using Auto = GarageJolusv.AutoAdministratieService.Models.Auto;
using ApiAuto = GarageJolusv.CommunicationModels.AutoAdministratieService.Models.Auto;
using AutoStatus = GarageJolusv.AutoAdministratieService.Models.AutoStatus;

namespace GarageJolusv.AutoAdministratieService.Test.Controllers;

public class AutoControllerTests
{
    private readonly Mock<IAutoRepository> _autoRepositoryMock = new();
    private readonly Mock<IOnderhoudsopdrachtService> _serviceMock = new();
    private readonly Mock<IAutoPublisher> _autoPublisherMock = new();
    
    [Fact]
    public void GetAutosOpTerrein_ShouldReturnListOfAutosFromRepositoryAsApiAutos()
    {
        // Arrange
        var listOfAutos = new List<Auto>
        {
            new(){Id = Guid.NewGuid(), NaamBestuurder = "Luuk", Kenteken = "123456789", Telefoonnummer = "0612345678", Adres = "adres"},
            new(){Id = Guid.NewGuid(), NaamBestuurder = "Sverre", Kenteken = "987654321", Telefoonnummer = "0687654321", Adres = "adres2"}
        };
        _autoRepositoryMock.Setup(ar => ar.GetAutosOpTerrein()).Returns(listOfAutos);
        var sut = new AutoController(_autoRepositoryMock.Object, _serviceMock.Object, _autoPublisherMock.Object);
        
        // Act
        var result = sut.GetAutosOpTerrein();
        
        // Assert
        Assert.IsAssignableFrom<IEnumerable<ApiAuto>>(result);
        Assert.Equal(listOfAutos.Select(a => a.Id), result.Select(a => a.Id));
    }

    [Fact]
    public async Task CreateOnderhoudsopdracht_ShouldRespondWithError_WhenModelStateIsNotValid()
    {
        // Arrange
        var command = new CreateOnderhoudsopdracht
        {
            Kilometerstand = 123,
            NaamEigenaar = "Luuk",
            Kenteken = new StringBuilder().Append('a', 21).ToString(),
            Telefoonnummer = "0612345678",
            IsApkKeuring = false,
            Merk = "Honda",
            MotorType = MotorTypes.Benzine,
            Onderhoudsomschrijving = "Test opdracht.",
            Type = "cb500x",
            Adres = "adres"
        };
        var sut = new AutoController(_autoRepositoryMock.Object, _serviceMock.Object, _autoPublisherMock.Object);
        sut.ModelState.AddModelError("Kenteken", "Kenteken is ongeldig.");
        
        // Act
        var result = await sut.CreateOnderhoudsopdracht(command);
        
        // Assert
        Assert.Equal("Verzoek is ongeldig.", result.Message);
        Assert.False(result.Success);
    }

    [Fact]
    public async Task CreateOnderhoudsopdracht_ShouldCallHandlerInService_WhenModelStateIsValid()
    {
        // Arrange
        var command = new CreateOnderhoudsopdracht
        {
            Kilometerstand = 123,
            NaamEigenaar = "Luuk",
            Kenteken = "123456789",
            Telefoonnummer = "0612345678",
            IsApkKeuring = false,
            Merk = "Honda",
            MotorType = MotorTypes.Benzine,
            Onderhoudsomschrijving = "Test opdracht.",
            Type = "cb500x",
            Adres = "adres"
        };
        var sut = new AutoController(_autoRepositoryMock.Object, _serviceMock.Object, _autoPublisherMock.Object);
        _serviceMock.Setup(s => s.HandleNewOnderhoudsopdrachtRequest(command))
            .ReturnsAsync("Verzoek aangemaakt.");
        
        // Act
        var result = await sut.CreateOnderhoudsopdracht(command);
        
        // Assert
        Assert.Equal("Verzoek aangemaakt.", result.Message);
        Assert.True(result.Success);
        _serviceMock.Verify(s => s.HandleNewOnderhoudsopdrachtRequest(command), Times.Once);
    }
    
    [Fact]
    public async Task AutoBestuurderGebeld_ShouldUpdateAutoStatus_WhenCalled()
    {
        // Arrange
        var autoId = Guid.NewGuid();
        var sut = new AutoController(_autoRepositoryMock.Object, _serviceMock.Object, _autoPublisherMock.Object);
        
        // Act
        await sut.AutoBestuurderGebeld(autoId);
        
        // Assert
        _autoPublisherMock.Verify(m => m.PublishStatusChanged(
            autoId,
            AutoStatus.BestuurderGebeld,
            It.IsAny<Guid>()
        ));
        _autoRepositoryMock.Verify(m => m.UpdateAutoStatus(autoId, AutoStatus.BestuurderGebeld));
    }
    
    [Fact]
    public async Task AutoOpgehaald_ShouldUpdateAutoStatus_WhenCalled()
    {
        // Arrange
        var autoId = Guid.NewGuid();
        var sut = new AutoController(_autoRepositoryMock.Object, _serviceMock.Object, _autoPublisherMock.Object);
        
        // Act
        await sut.AutoOpgehaald(autoId);
        
        // Assert
        _autoPublisherMock.Verify(m => m.PublishStatusChanged(
            autoId,
            AutoStatus.InSysteem,
            It.IsAny<Guid>()
        ));
        _autoRepositoryMock.Verify(m => m.UpdateAutoStatus(autoId, AutoStatus.InSysteem));
    }
    
    [Fact]
    public async Task SteekproefUitgevoerd_ShouldUpdateAutoStatus_WhenCalled()
    {
        // Arrange
        var autoId = Guid.NewGuid();
        var sut = new AutoController(_autoRepositoryMock.Object, _serviceMock.Object, _autoPublisherMock.Object);
        
        // Act
        await sut.SteekproefUitgevoerd(autoId);
        
        // Assert
        _autoPublisherMock.Verify(m => m.PublishStatusChanged(
            autoId,
            AutoStatus.Afgemeld,
            It.IsAny<Guid>()
        ));
        _autoRepositoryMock.Verify(m => m.UpdateAutoStatus(autoId, AutoStatus.Afgemeld));
    }
}