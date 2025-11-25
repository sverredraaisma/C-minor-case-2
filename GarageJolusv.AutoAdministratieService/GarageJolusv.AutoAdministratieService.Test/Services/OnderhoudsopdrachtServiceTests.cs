using GarageJolusv.AutoAdministratieService.Models;
using GarageJolusv.AutoAdministratieService.Publishers;
using GarageJolusv.AutoAdministratieService.Repositories;
using GarageJolusv.AutoAdministratieService.Services;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Commands.Onderhoudsopdracht;
using Moq;

namespace GarageJolusv.AutoAdministratieService.Test.Services;

public class OnderhoudsopdrachtServiceTests
{
    private readonly Mock<IAutoRepository> _autoRepositoryMock = new();
    private readonly Mock<IOnderhoudsopdrachtPublisher> _publisherMock = new();
    
    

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
        var sut = new OnderhoudsopdrachtService(_autoRepositoryMock.Object, _publisherMock.Object);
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
            Kenteken = "123456789"
        };
        var sut = new OnderhoudsopdrachtService(_autoRepositoryMock.Object, _publisherMock.Object);
        _autoRepositoryMock.Setup(ar => ar.GetAutoByKenteken(command.Kenteken))
            .Returns(new Auto
            {
                Kenteken = "123456789",
                NaamEigenaar = "Sverre"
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
            Kenteken = "123456789"
        };
        var sut = new OnderhoudsopdrachtService(_autoRepositoryMock.Object, _publisherMock.Object);
        _autoRepositoryMock.Setup(ar => ar.GetAutoByKenteken(command.Kenteken))
            .Returns(new Auto
            {
                Kenteken = "123456789",
                NaamEigenaar = "Luuk"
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
            Kenteken = "123456789"
        };
        var sut = new OnderhoudsopdrachtService(_autoRepositoryMock.Object, _publisherMock.Object);
        var auto = new Auto
        {
            Kenteken = "123456789",
            NaamEigenaar = "Luuk"
        };
        _autoRepositoryMock.Setup(ar => ar.GetAutoByKenteken(command.Kenteken))
            .Returns(auto);
        
        // Act
        var result = await sut.HandleNewOnderhoudsopdrachtRequest(command);
        
        // Assert
        Assert.Equal("Onderhoudsopdracht voor bekende auto aangemaakt.", result);
        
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
        var sut = new OnderhoudsopdrachtService(_autoRepositoryMock.Object, _publisherMock.Object);
        var auto = new Auto
        {
            Id = id,
            Kenteken = "123456789",
            NaamEigenaar = "Luuk"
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