using System.Text;
using GarageJolusv.AutoAdministratieService.Controllers;
using GarageJolusv.AutoAdministratieService.Models;
using GarageJolusv.AutoAdministratieService.Publishers;
using GarageJolusv.AutoAdministratieService.Repositories;
using GarageJolusv.AutoAdministratieService.Services;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Commands.Onderhoudsopdracht;
using Moq;

namespace GarageJolusv.AutoAdministratieService.Test.Controllers;

public class AutoControllerTests
{
    private readonly Mock<IAutoRepository> _autoRepositoryMock = new();
    private readonly Mock<IOnderhoudsopdrachtService> _serviceMock = new();
    
    [Fact]
    public void GetAutosOpTerrein_ShouldReturnListOfAutosFromRepository()
    {
        // Arrange
        var listOfAutos = new List<Auto>();
        _autoRepositoryMock.Setup(ar => ar.GetAutosOpTerrein()).Returns(listOfAutos);
        var sut = new AutoController(_autoRepositoryMock.Object, _serviceMock.Object);
        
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
        var sut = new AutoController(_autoRepositoryMock.Object, _serviceMock.Object);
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
            Kenteken = "123456789"
        };
        var sut = new AutoController(_autoRepositoryMock.Object, _serviceMock.Object);
        _serviceMock.Setup(s => s.HandleNewOnderhoudsopdrachtRequest(command))
            .ReturnsAsync("Verzoek aangemaakt.");
        
        // Act
        var result = await sut.CreateOnderhoudsopdracht(command);
        
        // Assert
        Assert.Equal("Verzoek aangemaakt.", result.Message);
        Assert.True(result.Success);
        _serviceMock.Verify(s => s.HandleNewOnderhoudsopdrachtRequest(command), Times.Once);
    }
}