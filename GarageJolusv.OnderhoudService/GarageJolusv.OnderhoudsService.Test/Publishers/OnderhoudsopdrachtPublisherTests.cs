
using GarageJolusv.CommunicationModels.AutoAdministratieService.Models;
using GarageJolusv.CommunicationModels.OnderhoudService.Events;
using GarageJolusv.OnderhoudService.Models;
using GarageJolusv.OnderhoudService.Publishers;
using Moq;
using Nijntje.EventRouting;

namespace GarageJolusv.OnderhoudsService.Test.Publishers;

public class OnderhoudsopdrachtPublisherTests
{
    [Fact]
    public async Task PublishOnderhoudsopdrachtAfgerond_ShouldPublishEventWithCorrectBodyAndTopic()
    {
        // Arrange
        var onderhoudsopdracht = new Onderhoudsopdracht
        {
            Id = 1,
            AutoId = Guid.Empty,
            Kenteken = "AA-BB-11",
            NaamEigenaar = "John Doe",
            Kilometerstand = 75000,
            MonteurKilometerstand = 75000,
            Telefoonnummer = null,
            Merk = null,
            Type = null,
            MotorType = "",
            Onderhoudsomschrijving = null,
            IsApkKeuring = true
        };
        var publisherMock = new Mock<INijntjePublisher>();

        var sut = new OnderhoudsopdrachtPublisher(publisherMock.Object);

        // Act
        await sut.PublishOnderhoudsopdrachtAfgerond(onderhoudsopdracht);

        // Assert
        publisherMock.Verify(
            m => m.PublishAsync(
                "GarageJolusv.OnderhoudService.OnderhoudsopdrachtAfgerond.Apk",
                It.Is<OnderhoudsopdrachtAfgerond>(oa =>
                    oa.AutoId == Guid.Empty &&
                    oa.Kenteken == "AA-BB-11" &&
                    oa.NaamEigenaar == "John Doe" &&
                    oa.Kilometerstand == 75000 &&
                    oa.Keuringsdatum != default
                )
            ), Times.Once);
    }

    [Fact]
    public async Task PublishOnderhoudsopdrachtAfgerond_ShouldSetKeuringsdatumToUtcNow()
    {
        // Arrange
        var onderhoudsopdracht = new Onderhoudsopdracht
        {
            AutoId = Guid.NewGuid(),
            Kenteken = "EE-FF-33",
            NaamEigenaar = "Test User",
            Kilometerstand = 100000,
            Telefoonnummer = null,
            Merk = null,
            Type = null,
            MotorType = "",
            Onderhoudsomschrijving = null
        };
        var publisherMock = new Mock<INijntjePublisher>();
        var beforePublish = DateTime.UtcNow;

        var sut = new OnderhoudsopdrachtPublisher(publisherMock.Object);

        // Act
        await sut.PublishOnderhoudsopdrachtAfgerond(onderhoudsopdracht);
        var afterPublish = DateTime.UtcNow;

        // Assert
        publisherMock.Verify(
            m => m.PublishAsync(
                It.IsAny<string>(),
                It.Is<OnderhoudsopdrachtAfgerond>(oa =>
                    oa.Keuringsdatum >= beforePublish &&
                    oa.Keuringsdatum <= afterPublish
                )
            ), Times.Once);
    } 

    [Fact]
    public async Task PublishOnderhoudsopdrachtGestart_ShouldPublishEventWithCorrectBodyAndTopic()
    {
        // Arrange
        var autoId = Guid.NewGuid();
        var publisherMock = new Mock<INijntjePublisher>();
        var sut = new OnderhoudsopdrachtPublisher(publisherMock.Object);
        // Act
        await sut.PublishOnderhoudsopdrachtGestart(autoId);
        // Assert
        publisherMock.Verify(
            m => m.PublishAsync(
                "GarageJolusv.OnderhoudService.OnderhoudsopdrachtGestart",
                It.Is<OnderhoudsopdrachtGestart>(og =>
                    og.autoId == autoId
                )
            ), Times.Once);
    }
}