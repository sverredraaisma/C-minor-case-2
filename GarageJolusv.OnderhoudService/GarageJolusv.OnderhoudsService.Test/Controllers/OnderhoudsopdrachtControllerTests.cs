using Castle.Core.Logging;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Models;
using GarageJolusv.CommunicationModels.OnderhoudService.Commands;
using GarageJolusv.CommunicationModels.OnderhoudService.Models;
using GarageJolusv.OnderhoudService.Controllers;
using GarageJolusv.OnderhoudService.Models;
using GarageJolusv.OnderhoudService.Services;
using Microsoft.AspNetCore.Mvc;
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
            new()
            {
                Id = 1,
                AutoId = Guid.NewGuid(),
                Kenteken = "BB-CC-33",
                NaamEigenaar = "Alice",
                Kilometerstand = 30000,
                Telefoonnummer = null,
                Merk = null,
                Type = null,
                MotorType = "",
                Onderhoudsomschrijving = null
            },
            new()
            {
                Id = 4,
                AutoId = Guid.NewGuid(),
                Kenteken = "DD-EE-55",
                NaamEigenaar = "Bob",
                Kilometerstand = 45000,
                Telefoonnummer = null,
                Merk = null,
                Type = null,
                MotorType = "",
                Onderhoudsomschrijving = null
            }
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
            .Returns([]);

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
            .Returns(Task.FromResult<Response>(null));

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
            .Returns(Task.FromResult<Response>(null));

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

    [Fact]
    public async Task CreateOnderhoudsopdracht_ShouldCallServiceWithCorrectParameters()
    {
        // Arrange
        var autoId = Guid.NewGuid();
        var onderhoudsopdrachtStarten = new OnderhoudsopdrachtStarten
        {
            MonteurKilometerstand = 50000
        };

        _serviceMock
            .Setup(s => s.OnderhoudsOpdrachtStarten(autoId, onderhoudsopdrachtStarten))
            .Returns(Task.FromResult<Response>(null));

        // Act
        await _controller.CreateOnderhoudsopdracht(autoId, onderhoudsopdrachtStarten);

        // Assert
        _serviceMock.Verify(s => s.OnderhoudsOpdrachtStarten(autoId, onderhoudsopdrachtStarten), Times.Once);
    }

    [Fact]
    public async Task CreateOnderhoudsopdracht_ShouldLogInformationWithAutoId()
    {
        // Arrange
        var autoId = Guid.NewGuid();
        var onderhoudsopdrachtStarten = new OnderhoudsopdrachtStarten
        {
            MonteurKilometerstand = 50000
        };
        _serviceMock
            .Setup(s => s.OnderhoudsOpdrachtStarten(autoId, onderhoudsopdrachtStarten))
            .Returns(Task.FromResult<Response>(null));
        // Act
        await _controller.CreateOnderhoudsopdracht(autoId, onderhoudsopdrachtStarten);
        // Assert
        _loggerMock.Verify(
            x => x.Log(
                It.Is<LogLevel>(l => l == LogLevel.Information),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Received request to starten onderhoudsopdracht") 
                                               && v.ToString()!.Contains(autoId.ToString())),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception?, string>>((v, t) => true)),
            Times.Once);
    }
    
    [Fact]
public void GetOnderhoudsopdrachtByAutoId_ShouldCallServiceAndReturnResult()
{
    // Arrange
    var autoId = Guid.NewGuid();
    var expected = new Onderhoudsopdracht
    {
        Id = 7,
        AutoId = autoId,
        Kenteken = "ZZ-99-YY",
        NaamEigenaar = null,
        Telefoonnummer = null,
        Merk = null,
        Type = null,
        MotorType = null,
        Kilometerstand = 0,
        Onderhoudsomschrijving = null
    };

    _serviceMock
        .Setup(s => s.GetById(autoId))
        .Returns(expected);

    // Act
    var result = _controller.GetOnderhoudsopdrachtByAutoId(autoId);

    // Assert
    Assert.Equal(expected, result);
    _serviceMock.Verify(s => s.GetById(autoId), Times.Once);
}

[Fact]
public void GetOnderhoudsopdrachtByAutoId_ShouldLogInformation()
{
    // Arrange
    var autoId = Guid.NewGuid();
    _serviceMock.Setup(s => s.GetById(autoId)).Returns(new Onderhoudsopdracht
    {
        AutoId = default,
        Kenteken = null,
        NaamEigenaar = null,
        Telefoonnummer = null,
        Merk = null,
        Type = null,
        MotorType = null,
        Kilometerstand = 0,
        Onderhoudsomschrijving = null
    });

    // Act
    _controller.GetOnderhoudsopdrachtByAutoId(autoId);

    // Assert
    _loggerMock.Verify(
        x => x.Log(
            It.Is<LogLevel>(l => l == LogLevel.Information),
            It.IsAny<EventId>(),
            It.Is<It.IsAnyType>((v, t) =>
                v.ToString()!.Contains("Fetching onderhoudsopdracht with id")
                && v.ToString()!.Contains(autoId.ToString())),
            It.IsAny<Exception>(),
            It.Is<Func<It.IsAnyType, Exception?, string>>((v, t) => true)),
        Times.Once);
}

[Fact]
public async Task WerkzaamheidToevoegen_ShouldCallServiceWithCorrectParameters()
{
    // Arrange
    var command = new AddWerkzaamheidToOnderhoudsopdracht
    {
        AutoId = Guid.NewGuid(),
        WerkzaamheidId = Guid.NewGuid()
    };

    // Act
    await _controller.WerkzaamheidToevoegen(command);

    // Assert
    _serviceMock.Verify(
        s => s.AddWerkzaamheidToOnderhoudsOpdracht(command.AutoId, command.WerkzaamheidId),
        Times.Once);
}

[Fact]
public async Task WerkzaamheidToevoegen_ShouldLogInformation()
{
    // Arrange
    var command = new AddWerkzaamheidToOnderhoudsopdracht
    {
        AutoId = Guid.NewGuid(),
        WerkzaamheidId = Guid.NewGuid()
    };

    // Act
    await _controller.WerkzaamheidToevoegen(command);

    // Assert
    _loggerMock.Verify(
        x => x.Log(
            It.Is<LogLevel>(l => l == LogLevel.Information),
            It.IsAny<EventId>(),
            It.Is<It.IsAnyType>((v, t) =>
                v.ToString()!.Contains("Received request to add werkzaamheid")
                && v.ToString()!.Contains(command.AutoId.ToString())
                && v.ToString()!.Contains(command.WerkzaamheidId.ToString())),
            It.IsAny<Exception>(),
            It.Is<Func<It.IsAnyType, Exception?, string>>((v, t) => true)),
        Times.Once);
}

[Fact]
public async Task UurtariefWerkzaamheidToevoegen_ShouldCallService()
{
    // Arrange
    var command = new AddUurtariefWerkzaamheidToOnderhoudsopdracht
    {
        AutoId = Guid.NewGuid(),
        WerkzaamheidId = Guid.NewGuid(),
        Beschrijving = "Test",
        Minuten = 40,
        Uren = 1
    };

    // Act
    await _controller.UurtariefWerkzaamheidToevoegen(command);

    // Assert
    _serviceMock.Verify(
        s => s.AddUurtariefWerkzaamheidToOnderhoudsOpdracht(command),
        Times.Once);
}

[Fact]
public async Task UurtariefWerkzaamheidToevoegen_ShouldLogInformation()
{
    // Arrange
    var command = new AddUurtariefWerkzaamheidToOnderhoudsopdracht
    {
        AutoId = Guid.NewGuid(),
        WerkzaamheidId = Guid.NewGuid(),
        Minuten = 0,
        Uren = 0,
        Beschrijving = null
    };

    // Act
    await _controller.UurtariefWerkzaamheidToevoegen(command);

    // Assert
    _loggerMock.Verify(
        x => x.Log(
            It.Is<LogLevel>(l => l == LogLevel.Information),
            It.IsAny<EventId>(),
            It.Is<It.IsAnyType>((v, t) =>
                v.ToString()!.Contains("Received request to add werkzaamheid")
                && v.ToString()!.Contains(command.AutoId.ToString())
                && v.ToString()!.Contains(command.WerkzaamheidId.ToString())),
            It.IsAny<Exception>(),
            It.Is<Func<It.IsAnyType, Exception?, string>>((v, t) => true)),
        Times.Once);
}

[Fact]
public async Task VoegStartgegevensToe_ShouldCallServiceWithCorrectParameters()
{
    // Arrange
    var autoId = Guid.NewGuid();
    var start = new OnderhoudsopdrachtStarten
    {
        MonteurKilometerstand = 140000
    };

    _serviceMock
        .Setup(s => s.StartGegevensToevoegen(autoId, start))
        .Returns(Task.FromResult<Response>(null));

    // Act
    await _controller.VoegStartgegeventToe(autoId, start);

    // Assert
    _serviceMock.Verify(s => s.StartGegevensToevoegen(autoId, start), Times.Once);
}

[Fact]
public async Task VoegStartgegevensToe_ShouldLogInformation()
{
    // Arrange
    var autoId = Guid.NewGuid();
    var start = new OnderhoudsopdrachtStarten { MonteurKilometerstand = 100000 };

    _serviceMock
        .Setup(s => s.StartGegevensToevoegen(autoId, start))
        .Returns(Task.FromResult<Response>(null));

    // Act
    await _controller.VoegStartgegeventToe(autoId, start);

    // Assert
    _loggerMock.Verify(
        x => x.Log(
            It.Is<LogLevel>(l => l == LogLevel.Information),
            It.IsAny<EventId>(),
            It.Is<It.IsAnyType>((v, t) =>
                v.ToString()!.Contains("Received request to starten onderhoudsopdracht")
                && v.ToString()!.Contains(autoId.ToString())),
            It.IsAny<Exception>(),
            It.Is<Func<It.IsAnyType, Exception?, string>>((v, t) => true)),
        Times.Once);
}

}