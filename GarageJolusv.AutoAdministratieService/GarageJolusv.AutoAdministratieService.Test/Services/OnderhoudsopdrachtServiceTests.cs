using GarageJolusv.AutoAdministratieService.Models;
using GarageJolusv.AutoAdministratieService.Publishers;
using GarageJolusv.AutoAdministratieService.Repositories;
using GarageJolusv.AutoAdministratieService.Services;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Commands.Onderhoudsopdracht;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Models;
using Moq;
using AutoStatus = GarageJolusv.AutoAdministratieService.Models.AutoStatus;

namespace GarageJolusv.AutoAdministratieService.Test.Services;

public class OnderhoudsopdrachtServiceTests
{
    private readonly Mock<IAutoRepository> _autoRepositoryMock = new();
    private readonly Mock<IOnderhoudsopdrachtPublisher> _publisherMock = new();
    private readonly Mock<IAutoPublisher> _autoPublisherMock = new();
    
    

    [Fact]
    public async Task CreateOnderhoudsopdracht_ShouldAddAuto_WhenAutoWithKentekenIsNotFound()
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
            Type = "cb500x"
        };
        var sut = new OnderhoudsopdrachtService(_autoRepositoryMock.Object, _publisherMock.Object, _autoPublisherMock.Object);
        _autoRepositoryMock.Setup(ar => ar.GetAutoByKenteken(command.Kenteken)).Returns((Auto?)null);
        
        // Act
        var result = await sut.HandleNewOnderhoudsopdrachtRequest(command);
        
        // Assert
        Assert.Equal("Onderhoudsopdracht voor nieuwe auto aangemaakt.", result);
        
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
            Kenteken = "123456789",
            Telefoonnummer = "0612345678",
            IsApkKeuring = false,
            Merk = "Honda",
            MotorType = MotorTypes.Benzine,
            Onderhoudsomschrijving = "Test opdracht.",
            Type = "cb500x"
        };
        var sut = new OnderhoudsopdrachtService(_autoRepositoryMock.Object, _publisherMock.Object, _autoPublisherMock.Object);
        _autoRepositoryMock.Setup(ar => ar.GetAutoByKenteken(command.Kenteken))
            .Returns(new Auto
            {
                Kenteken = "123456789",
                NaamEigenaar = "Sverre",
                Telefoonnummer = "0612345678"
            });
        
        // Act
        var result = await sut.HandleNewOnderhoudsopdrachtRequest(command);
        
        // Assert
        Assert.Equal("Onderhoudsopdracht voor nieuwe auto aangemaakt.", result);
        
        _autoRepositoryMock.Verify(ar => ar.AddAuto(It.Is<Auto>(a => a.Kenteken == command.Kenteken)), Times.Once);
    }

    [Fact]
    public async Task CreateOnderhoudsopdracht_ShouldAddAuto_WhenAutoWithKentekenDoesNotMatchNumber()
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
            Type = "cb500x"
        };
        var sut = new OnderhoudsopdrachtService(_autoRepositoryMock.Object, _publisherMock.Object, _autoPublisherMock.Object);
        _autoRepositoryMock.Setup(ar => ar.GetAutoByKenteken(command.Kenteken))
            .Returns(new Auto
            {
                Kenteken = "123456789",
                NaamEigenaar = "Luuk",
                Telefoonnummer = "0687654321"
            });
        
        // Act
        var result = await sut.HandleNewOnderhoudsopdrachtRequest(command);
        
        // Assert
        Assert.Equal("Onderhoudsopdracht voor nieuwe auto aangemaakt.", result);
        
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
            Kenteken = "123456789",
            Telefoonnummer = "0612345678",
            IsApkKeuring = false,
            Merk = "Honda",
            MotorType = MotorTypes.Benzine,
            Onderhoudsomschrijving = "Test opdracht.",
            Type = "cb500x"
        };
        var sut = new OnderhoudsopdrachtService(_autoRepositoryMock.Object, _publisherMock.Object, _autoPublisherMock.Object);
        _autoRepositoryMock.Setup(ar => ar.GetAutoByKenteken(command.Kenteken))
            .Returns(new Auto
            {
                Kenteken = "123456789",
                NaamEigenaar = "Luuk",
                Telefoonnummer = "0612345678"
            });
        
        // Act
        var result = await sut.HandleNewOnderhoudsopdrachtRequest(command);
        
        // Assert
        Assert.Equal("Onderhoudsopdracht voor bekende auto aangemaakt.", result);
        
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
            Kenteken = "123456789",
            Telefoonnummer = "0612345678",
            IsApkKeuring = false,
            Merk = "Honda",
            MotorType = MotorTypes.Benzine,
            Onderhoudsomschrijving = "Test opdracht.",
            Type = "cb500x"
        };
        var sut = new OnderhoudsopdrachtService(_autoRepositoryMock.Object, _publisherMock.Object, _autoPublisherMock.Object);
        var auto = new Auto
        {
            Kenteken = "123456789",
            NaamEigenaar = "Luuk",
            Telefoonnummer = "0612345678"
        };
        _autoRepositoryMock.Setup(ar => ar.GetAutoByKenteken(command.Kenteken))
            .Returns(auto);
        
        // Act
        var result = await sut.HandleNewOnderhoudsopdrachtRequest(command);
        
        // Assert
        Assert.Equal("Onderhoudsopdracht voor bekende auto aangemaakt.", result);
        
        _publisherMock.Verify(p => p.PublishOnderhoudsopdrachtSubmitted(auto, It.Is<Onderhoudsopdracht>(o => o.Kilometerstand == 123)), Times.Once);
        _autoPublisherMock.Verify(p => p.PublishStatusChanged(It.IsAny<Guid>(), AutoStatus.Aangemeld, It.IsAny<Guid>()), Times.Once);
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
            Kenteken = "123456789",
            Telefoonnummer = "0612345678",
            IsApkKeuring = false,
            Merk = "Honda",
            MotorType = MotorTypes.Benzine,
            Onderhoudsomschrijving = "Test opdracht.",
            Type = "cb500x"
        };
        var sut = new OnderhoudsopdrachtService(_autoRepositoryMock.Object, _publisherMock.Object, _autoPublisherMock.Object);
        var auto = new Auto
        {
            Id = id,
            Kenteken = "123456789",
            NaamEigenaar = "Luuk",
            Telefoonnummer = "0612345678"
        };
        _autoRepositoryMock.Setup(ar => ar.GetAutoByKenteken(command.Kenteken))
            .Returns(auto);
        
        // Act
        var result = await sut.HandleNewOnderhoudsopdrachtRequest(command);
        
        // Assert
        Assert.Equal("Onderhoudsopdracht voor bekende auto aangemaakt.", result);
        
        _autoRepositoryMock.Verify(ar => ar.UpdateAutoStatus(id, AutoStatus.Aangemeld), Times.Once); 
    }
}