
using GarageJolusv.CommunicationModels.OnderhoudService.Events;
using GarageJolusv.OnderhoudService.Models;
using GarageJolusv.OnderhoudService.Publishers;
using Moq;
using Nijntje.EventRouting;

namespace GarageJolusv.OnderhoudsService.Test.Publishers;

public class OnderhoudsopdrachtPublisherTests
{
    [Fact]
    public async Task PublishOnderhoudsopdrachtAfgerond_ShouldPublishEventWithCorrectBody()
    {
        // Arrange
        var onderhoudsopdracht = new Onderhoudsopdracht
        {
            Id = 1,
            AutoId = Guid.Empty,
            Kenteken = "AA-BB-11",
            NaamEigenaar = "John Doe",
            Kilometerstand = 75000
        };
        var publisherMock = new Mock<INijntjePublisher>();

        var sut = new OnderhoudsopdrachtPublisher(publisherMock.Object);

        // Act
        await sut.PublishOnderhoudsopdrachtAfgerond(onderhoudsopdracht);

        // Assert
        publisherMock.Verify(
            m => m.PublishAsync(
                It.IsAny<string>(),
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
    public async Task PublishOnderhoudsopdrachtAfgerond_ShouldPublishEventWithCorrectTopic()
    {
        // Arrange
        var onderhoudsopdracht = new Onderhoudsopdracht
        {
            AutoId = Guid.NewGuid(),
            Kenteken = "CC-DD-22",
            NaamEigenaar = "Jane Smith",
            Kilometerstand = 50000
        };
        var publisherMock = new Mock<INijntjePublisher>();

        var sut = new OnderhoudsopdrachtPublisher(publisherMock.Object);

        // Act
        await sut.PublishOnderhoudsopdrachtAfgerond(onderhoudsopdracht);

        // Assert
        publisherMock.Verify(
            m => m.PublishAsync(
                "GarageJolusv.OnderhoudService.OnderhoudsopdrachtAfgerond.Apk",
                It.IsAny<OnderhoudsopdrachtAfgerond>()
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
            Kilometerstand = 100000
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
}