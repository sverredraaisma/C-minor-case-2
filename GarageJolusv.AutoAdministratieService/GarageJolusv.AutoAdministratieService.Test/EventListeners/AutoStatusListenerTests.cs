using GarageJolusv.AutoAdministratieService.EventListeners;
using GarageJolusv.AutoAdministratieService.Models;
using GarageJolusv.AutoAdministratieService.Publishers;
using GarageJolusv.AutoAdministratieService.Repositories;
using GarageJolusv.CommunicationModels.OnderhoudService.Events;
using GarageJolusv.CommunicationModels.RdwIntegratie.Events;
using Moq;

namespace GarageJolusv.AutoAdministratieService.Test.EventListeners;

public class AutoStatusListenerTests
{
    private readonly Mock<IAutoPublisher> _autoPublisherMock = new();
    private readonly Mock<IAutoRepository> _autoRepositoryMock = new();

    [Fact]
    public async Task HandleOnderhoudsopdrachtGestart_ShouldUpdateAutoStatus_WhenCalled()
    {
        // Arrange
        var autoId = Guid.NewGuid();
        var correlationId = Guid.NewGuid();
        var sut = new AutoStatusListener(_autoRepositoryMock.Object, _autoPublisherMock.Object);
        var @event = new OnderhoudsopdrachtGestart(correlationId)
        {
            autoId = autoId,
        };
        
        // Act
        await sut.HandleOnderhoudsopdrachtGestart(@event);
        
        // Assert
        _autoPublisherMock.Verify(m => m.PublishStatusChanged(
            autoId,
            AutoStatus.InOnderhoudGenomen,
            correlationId
        ));
        _autoRepositoryMock.Verify(m => m.UpdateAutoStatus(autoId, AutoStatus.InOnderhoudGenomen));
    }
    
    [Fact]
    public async Task HandleOnderhoudAfgerondApk_ShouldUpdateAutoStatus_WhenCalled()
    {
        // Arrange
        var autoId = Guid.NewGuid();
        var correlationId = Guid.NewGuid();
        var sut = new AutoStatusListener(_autoRepositoryMock.Object, _autoPublisherMock.Object);
        var @event = new OnderhoudsopdrachtAfgerond(correlationId)
        {
            AutoId = autoId,
            Kenteken = "123456789",
            Keuringsdatum = new DateTime(),
            Kilometerstand = 123,
            NaamEigenaar = "Luuk"
        };
        
        // Act
        await sut.HandleOnderhoudAfgerondApk(@event);
        
        // Assert
        _autoPublisherMock.Verify(m => m.PublishStatusChanged(
            autoId,
            AutoStatus.KlaarGemeld,
            correlationId
        ));
        _autoRepositoryMock.Verify(m => m.UpdateAutoStatus(autoId, AutoStatus.KlaarGemeld));
    }
    
    [Fact]
    public async Task HandleOnderhoudAfgerondStandaard_ShouldUpdateAutoStatus_WhenCalled()
    {
        // Arrange
        var autoId = Guid.NewGuid();
        var correlationId = Guid.NewGuid();
        var sut = new AutoStatusListener(_autoRepositoryMock.Object, _autoPublisherMock.Object);
        var @event = new OnderhoudsopdrachtAfgerond(correlationId)
        {
            AutoId = autoId,
            Kenteken = "123456789",
            Keuringsdatum = new DateTime(),
            Kilometerstand = 123,
            NaamEigenaar = "Luuk"
        };
        
        // Act
        await sut.HandleOnderhoudAfgerondStandaard(@event);
        
        // Assert
        _autoPublisherMock.Verify(m => m.PublishStatusChanged(
            autoId,
            AutoStatus.Afgemeld,
            correlationId
        ));
        _autoRepositoryMock.Verify(m => m.UpdateAutoStatus(autoId, AutoStatus.Afgemeld));
    }
    
    [Fact]
    public async Task HandleKeuringRegistratieAfgerond_ShouldUpdateAutoStatus_WhenCalledWithSteekproef()
    {
        // Arrange
        var autoId = Guid.NewGuid();
        var correlationId = Guid.NewGuid();
        var sut = new AutoStatusListener(_autoRepositoryMock.Object, _autoPublisherMock.Object);
        var @event = new KeuringRegistratieAfgerond(correlationId)
        {
            AutoId = autoId,
            HasSteekproef = true
        };
        
        // Act
        await sut.HandleKeuringRegistratieAfgerond(@event);
        
        // Assert
        _autoPublisherMock.Verify(m => m.PublishStatusChanged(
            autoId,
            AutoStatus.InSteekProef,
            correlationId
        ));
        _autoRepositoryMock.Verify(m => m.UpdateAutoStatus(autoId, AutoStatus.InSteekProef));
    }
    
    [Fact]
    public async Task HandleKeuringRegistratieAfgerond_ShouldUpdateAutoStatus_WhenCalledWithoutSteekproef()
    {
        // Arrange
        var autoId = Guid.NewGuid();
        var correlationId = Guid.NewGuid();
        var sut = new AutoStatusListener(_autoRepositoryMock.Object, _autoPublisherMock.Object);
        var @event = new KeuringRegistratieAfgerond(correlationId)
        {
            AutoId = autoId,
            HasSteekproef = false
        };
        
        // Act
        await sut.HandleKeuringRegistratieAfgerond(@event);
        
        // Assert
        _autoPublisherMock.Verify(m => m.PublishStatusChanged(
            autoId,
            AutoStatus.Afgemeld,
            correlationId
        ));
        _autoRepositoryMock.Verify(m => m.UpdateAutoStatus(autoId, AutoStatus.Afgemeld));
    }
}