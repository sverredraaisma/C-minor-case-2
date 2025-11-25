using GarageJolusv.AutoAdministratieService.Models;
using GarageJolusv.AutoAdministratieService.Publishers;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Events;
using Moq;
using Nijntje.EventRouting;
using ApiStatus = GarageJolusv.CommunicationModels.AutoAdministratieService.Models.AutoStatus;

namespace GarageJolusv.AutoAdministratieService.Test.Publishers;

public class AutoPublisherTests
{
    private readonly Mock<INijntjePublisher> _publisherMock = new();
    
    [Theory]
    [InlineData(AutoStatus.InSysteem, ApiStatus.InSysteem, "GarageJolusv.AutoAdministratieService.AutoStatusChanged.InSysteem")]
    [InlineData(AutoStatus.Aangemeld, ApiStatus.Aangemeld, "GarageJolusv.AutoAdministratieService.AutoStatusChanged.Aangemeld")]
    [InlineData(AutoStatus.Afgemeld, ApiStatus.Afgemeld, "GarageJolusv.AutoAdministratieService.AutoStatusChanged.Afgemeld")]
    [InlineData(AutoStatus.InSteekProef, ApiStatus.InSteekProef, "GarageJolusv.AutoAdministratieService.AutoStatusChanged.InSteekProef")]
    [InlineData(AutoStatus.Opgehaald, ApiStatus.Opgehaald, "GarageJolusv.AutoAdministratieService.AutoStatusChanged.Opgehaald")]
    [InlineData(AutoStatus.KlaarGemeld, ApiStatus.KlaarGemeld, "GarageJolusv.AutoAdministratieService.AutoStatusChanged.KlaarGemeld")]
    [InlineData(AutoStatus.BestuurderGebeld, ApiStatus.BestuurderGebeld, "GarageJolusv.AutoAdministratieService.AutoStatusChanged.BestuurderGebeld")]
    [InlineData(AutoStatus.InOnderhoudGenomen, ApiStatus.InOnderhoudGenomen, "GarageJolusv.AutoAdministratieService.AutoStatusChanged.InOnderhoudGenomen")]
    public async Task PublishStatusChanged_ShouldPublishEventWithCorrectBody(
        AutoStatus status,
        ApiStatus expectedStatus,
        string expectedTopic
        )
    {
        // Arrange
        var sut = new AutoPublisher(_publisherMock.Object);
        
        // Act
        await sut.PublishStatusChanged(Guid.NewGuid(), status);
        
        // Assert
        _publisherMock.Verify(p => p.PublishAsync(
            expectedTopic,
            It.Is<AutoStatusChanged>(asc => asc.Status == expectedStatus)
        ));
    }
}