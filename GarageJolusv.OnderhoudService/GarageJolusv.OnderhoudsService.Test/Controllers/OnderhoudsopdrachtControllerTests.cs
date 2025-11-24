using GarageJolusv.OnderhoudService.Controllers;
using GarageJolusv.OnderhoudService.Models;
using GarageJolusv.OnderhoudService.Services;
using Microsoft.Extensions.Logging;
using Moq;

namespace GarageJolusv.OnderhoudsService.Test.Controllers;

public class OnderhoudsopdrachtControllerTests
{
    private readonly Mock<IOnderhoudsopdrachtService> _serviceMock = new();
    private readonly Mock<ILogger<OnderhoudsopdrachtController>> _loggerMock = new();
    private readonly OnderhoudsopdrachtController _controller;

    public OnderhoudsopdrachtControllerTests()
    {
        _controller = new OnderhoudsopdrachtController(_serviceMock.Object, _loggerMock.Object);
    }

    [Fact]
    public void GetAllOnderhoudsopdrachten_ShouldReturnAllOpdrachten()
    {
        // Arrange
        var expectedOpdrachten = new List<Onderhoudsopdracht>
        {
            new() { Id = 1, AutoId = Guid.NewGuid(), Kenteken = "BB-CC-33", NaamEigenaar = "Alice", Kilometerstand = 30000 },
            new() { Id = 4, AutoId = Guid.NewGuid(), Kenteken = "DD-EE-55", NaamEigenaar = "Bob", Kilometerstand = 45000 }
        };

        _serviceMock
            .Setup(s => s.GetAllOnderhoudsopdrachten())
            .Returns(expectedOpdrachten);

        // Act
        var result = _controller.GetAllOnderhoudsopdrachten();

        // Assert
        Assert.Equivalent(expectedOpdrachten, result);
        _serviceMock.Verify(s => s.GetAllOnderhoudsopdrachten(), Times.Once);
    }

    [Fact]
    public void GetAllOnderhoudsopdrachten_ShouldLogInformation()
    {
        // Arrange
        _serviceMock
            .Setup(s => s.GetAllOnderhoudsopdrachten())
            .Returns(new List<Onderhoudsopdracht>());

        // Act
        _controller.GetAllOnderhoudsopdrachten();

        // Assert
        _loggerMock.Verify(
            x => x.Log(
                It.Is<LogLevel>(l => l == LogLevel.Information),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Fetching all onderhoudsopdrachten")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception?, string>>((v, t) => true)),
            Times.Once);
    }

    [Fact]
    public async Task OnderhoudsOpdrachtAfronden_ShouldCallServiceWithCorrectAutoId()
    {
        // Arrange
        var autoId = Guid.NewGuid();
        _serviceMock
            .Setup(s => s.OnderhoudsOpdrachtAfronden(autoId))
            .Returns(Task.CompletedTask);

        // Act
        await _controller.OnderhoudsOpdrachtAfronden(autoId);

        // Assert
        _serviceMock.Verify(s => s.OnderhoudsOpdrachtAfronden(autoId), Times.Once);
    }

    [Fact]
    public async Task OnderhoudsOpdrachtAfronden_ShouldLogInformationWithAutoId()
    {
        // Arrange
        var autoId = Guid.NewGuid();
        _serviceMock
            .Setup(s => s.OnderhoudsOpdrachtAfronden(autoId))
            .Returns(Task.CompletedTask);

        // Act
        await _controller.OnderhoudsOpdrachtAfronden(autoId);

        // Assert
        _loggerMock.Verify(
            x => x.Log(
                It.Is<LogLevel>(l => l == LogLevel.Information),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Received request to afronden onderhoudsopdracht") 
                                               && v.ToString()!.Contains(autoId.ToString())),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception?, string>>((v, t) => true)),
            Times.Once);
    }
}