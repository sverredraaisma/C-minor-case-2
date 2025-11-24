using GarageJolusv.CommunicationModels.RdwIntegratie.Events;
using GarageJolusv.RdwIntegratie.Publishers;
using Moq;
using Nijntje.EventRouting;
using Nijntje.Events;

namespace GarageJolusv.RdwIntegratie.Test.Publishers;

public class KeuringResultaatPublisherTests
{
    [Fact]
    public void PublishKeuringVerzoekResultaat_ShouldCallPublishAsync_Once()
    {
        // Arrange
        var publisherMock = new Mock<INijntjePublisher>();
        var sut = new KeuringResultaatPublisher(publisherMock.Object);
        
        // Act
        sut.PublishKeuringVerzoekResultaat(Guid.NewGuid(), Guid.NewGuid(), true);
        
        // Assert

        publisherMock.Verify(
            x => x.PublishAsync(
                "GarageJolusv.RdwIntegratie.KeuringRegistratieAfgerond",
                It.IsAny<KeuringRegistratieAfgerond>()),
            Times.Once);
    }
    
    [Fact]
    public void PublishKeuringVerzoekResultaat_ShouldCallPublishAsync_WithCorrectTopic()
    {
        // Arrange
        var publisherMock = new Mock<INijntjePublisher>();
        
        KeuringRegistratieAfgerond? capturedEvent = null;
        string? capturedTopic = null;
        
        publisherMock
            .Setup(m => m.PublishAsync(
                It.IsAny<string>(), 
                It.IsAny<DomainEvent>()))
            .Callback<string, object>((topic, evt) =>
            {
                capturedTopic = topic;
                capturedEvent = evt as KeuringRegistratieAfgerond;
            })
            .Returns(Task.CompletedTask);

        
        var sut = new KeuringResultaatPublisher(publisherMock.Object);
        
        // Act
        sut.PublishKeuringVerzoekResultaat(Guid.NewGuid(), Guid.NewGuid(), true);
        
        // Assert

        publisherMock.Verify(
            x => x.PublishAsync(
                "GarageJolusv.RdwIntegratie.KeuringRegistratieAfgerond",
                It.IsAny<KeuringRegistratieAfgerond>()),
            Times.Once);
    }
    
    [Fact]
    public void PublishKeuringVerzoekResultaat_ShouldCallPublishAsync_WithEventsWhenSteekproefTrue()
    {
        // Arrange
        var publisherMock = new Mock<INijntjePublisher>();
        var autoId = Guid.NewGuid();
        KeuringRegistratieAfgerond? capturedEvent = null;
        string? capturedTopic = null;
        
        publisherMock
            .Setup(m => m.PublishAsync(
                It.IsAny<string>(), 
                It.IsAny<DomainEvent>()))
            .Callback<string, object>((topic, evt) =>
            {
                capturedTopic = topic;
                capturedEvent = evt as KeuringRegistratieAfgerond;
            })
            .Returns(Task.CompletedTask);

        
        var sut = new KeuringResultaatPublisher(publisherMock.Object);
        
        // Act
        sut.PublishKeuringVerzoekResultaat(Guid.NewGuid(), autoId, true);
        
        // Assert
        Assert.NotNull(capturedEvent);
        Assert.Equal(autoId,capturedEvent.AutoId);
        Assert.True(capturedEvent.HasSteekproef);
    } 
      
    [Fact]
    public void PublishKeuringVerzoekResultaat_ShouldCallPublishAsync_WithEventsWhenSteekproefFalse()
    {
        // Arrange
        var publisherMock = new Mock<INijntjePublisher>();
        var autoId = Guid.NewGuid();
        KeuringRegistratieAfgerond? capturedEvent = null;
        string? capturedTopic = null;
        
        publisherMock
            .Setup(m => m.PublishAsync(
                It.IsAny<string>(), 
                It.IsAny<DomainEvent>()))
            .Callback<string, object>((topic, evt) =>
            {
                capturedTopic = topic;
                capturedEvent = evt as KeuringRegistratieAfgerond;
            })
            .Returns(Task.CompletedTask);

        
        var sut = new KeuringResultaatPublisher(publisherMock.Object);
        
        // Act
        sut.PublishKeuringVerzoekResultaat(Guid.NewGuid(), autoId, false);
        
        // Assert
        Assert.NotNull(capturedEvent);
        Assert.Equal(autoId,capturedEvent.AutoId);
        Assert.False(capturedEvent.HasSteekproef);
    } 
}
