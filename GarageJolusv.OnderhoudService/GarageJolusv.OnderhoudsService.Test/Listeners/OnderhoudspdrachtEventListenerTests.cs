using GarageJolusv.CommunicationModels.AutoAdministratieService.Events;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Models;
using GarageJolusv.OnderhoudService.Listeners;
using GarageJolusv.OnderhoudService.Models;
using GarageJolusv.OnderhoudService.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace GarageJolusv.OnderhoudsService.Test.Listeners;

public class OnderhoudspdrachtEventListenerTests
{
    [Fact]
    public void OnderhoudOpdrachtSubmitted_ShouldMapEventAndCallService()
    {
        // Arrange
        var mockService = new Mock<IOnderhoudsopdrachtService>();
        var listener = new OnderhoudspdrachtEventListener(mockService.Object, NullLogger<OnderhoudspdrachtEventListener>.Instance);

        var autoId = Guid.NewGuid();
        var eventData = new OnderhoudsopdrachtSubmitted(Guid.NewGuid())
        {
            AutoId = autoId,
            Kenteken = "AB-123-CD",
            NaamEigenaar = "Jan Jansen",
            Kilometerstand = 125000,
            Telefoonnummer = "0612345678",
            IsApkKeuring = false,
            Merk = "Merk",
            Type = "type",
            MotorType = MotorTypes.Benzine,
            Onderhoudsomschrijving = "Onderhoudsomschrijving"
        };

        // Act
        listener.OnderhoudOpdrachtSubmitted(eventData);

        // Assert
        mockService.Verify(s => s.CreateOnderhoudsopdracht(
            It.Is<Onderhoudsopdracht>(o =>
                o.AutoId == autoId &&
                o.Kenteken == "AB-123-CD" &&
                o.NaamEigenaar == "Jan Jansen" &&
                o.Kilometerstand == 125000)),
            Times.Once);
    }

    [Fact]
    public void OnderhoudOpdrachtSubmitted_ShouldLogInformation()
    {
        // Arrange
        var mockService = new Mock<IOnderhoudsopdrachtService>();
        var mockLogger = new Mock<ILogger<OnderhoudspdrachtEventListener>>();
        var listener = new OnderhoudspdrachtEventListener(mockService.Object, mockLogger.Object);
        var eventData = new OnderhoudsopdrachtSubmitted(Guid.NewGuid())
        {
            AutoId = Guid.NewGuid(),
            Kenteken = "AB-123-CD",
            NaamEigenaar = "Jan Jansen",
            Kilometerstand = 125000,
            Telefoonnummer = "0612345678",
            IsApkKeuring = false,
            Merk = "Merk",
            Type = "type",
            MotorType = MotorTypes.Benzine,
            Onderhoudsomschrijving = "Onderhoudsomschrijving"
        };
        // Act
        listener.OnderhoudOpdrachtSubmitted(eventData);
        // Assert
        mockLogger.Verify(
            x => x.Log(
                It.Is<LogLevel>(l => l == LogLevel.Information),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Received OnderhoudsopdrachtSubmitted event for AutoId")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception?, string>>((v, t) => true)),
            Times.Once);

    }
}

