using GarageJolusv.AutoAdministratieService.EFMappings;
using GarageJolusv.AutoAdministratieService.Integration.Test.TestTools;
using GarageJolusv.AutoAdministratieService.Models;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Events;
using GarageJolusv.CommunicationModels.OnderhoudService.Events;
using GarageJolusv.CommunicationModels.RdwIntegratie.Events;
using Microsoft.Extensions.DependencyInjection;
using Nijntje.Builder;
using Nijntje.EventRouting;
using ApiStatus = GarageJolusv.CommunicationModels.AutoAdministratieService.Models.AutoStatus;


namespace GarageJolusv.AutoAdministratieService.Integration.Test.EventListeners;

public class AutoStatusListenerTests: IAsyncLifetime
{
    private readonly AutoAdministratieHelper _autoAdministratie = new();
    private readonly ManualResetEventSlim _messageReceivedEvent = new(false);
    private readonly AutoStatusListenerTestsEventListener _eventListener = new();
    
    public async Task InitializeAsync()
    {
        _autoAdministratie.Builder.Services.AddSingleton(_eventListener);
        await _autoAdministratie.Initialize();
    }

    public async Task DisposeAsync()
    {
        await _autoAdministratie.DisposeAsync();
    }

    [Fact]
    public async Task HandleOnderhoudsopdrachtGestart_ShouldUpdateDatabaseAndPublishEvent()
    {
        // Arrange
        using var scope = _autoAdministratie.App.Services.CreateScope();
        await using var autoAdministratieContext = scope.ServiceProvider.GetRequiredService<AutoAdministratieContext>();
        var testAuto = new Auto
        {
            NaamBestuurder = "Test",
            Kenteken = "123456",
            Telefoonnummer = "0612345678",
            Adres = "adres",
            Status = AutoStatus.Aangemeld
        };
        
        autoAdministratieContext.Autos.Add(testAuto);
        await autoAdministratieContext.SaveChangesAsync();
        var sut = ActivatorUtilities.GetServiceOrCreateInstance<INijntjePublisher>(scope.ServiceProvider);
        
        AutoStatusChanged? autoStatusChanged = null;

        _eventListener.AutoStatusChangedReceived += (args) =>
        {
            autoStatusChanged = args;
            _messageReceivedEvent.Set();
        };

        var @event = new OnderhoudsopdrachtGestart(Guid.NewGuid())
        {
            autoId = testAuto.Id,
        };
        
        // Act
        await sut.PublishAsync("GarageJolusv.OnderhoudService.OnderhoudsopdrachtGestart", @event);

        // Assert
        Assert.True(_messageReceivedEvent.Wait(10000));
        Assert.NotNull(autoStatusChanged);
        Assert.Equal(@event.CorrelationId, autoStatusChanged.CorrelationId);
        Assert.Equal(testAuto.Id, autoStatusChanged.AutoId);
        Assert.Equal(ApiStatus.InOnderhoudGenomen, autoStatusChanged.Status);
    }

    [Fact]
    public async Task HandleOnderhoudAfgerondApk_ShouldUpdateDatabaseAndPublishEvent()
    {
        // Arrange
        using var scope = _autoAdministratie.App.Services.CreateScope();
        await using var autoAdministratieContext = scope.ServiceProvider.GetRequiredService<AutoAdministratieContext>();
        var testAuto = new Auto
        {
            NaamBestuurder = "Test",
            Kenteken = "123456",
            Telefoonnummer = "0612345678",
            Adres = "adres",
            Status = AutoStatus.InOnderhoudGenomen
        };
        
        autoAdministratieContext.Autos.Add(testAuto);
        await autoAdministratieContext.SaveChangesAsync();
        var sut = ActivatorUtilities.GetServiceOrCreateInstance<INijntjePublisher>(scope.ServiceProvider);
        
        AutoStatusChanged? autoStatusChanged = null;

        _eventListener.AutoStatusChangedReceived += (args) =>
        {
            autoStatusChanged = args;
            _messageReceivedEvent.Set();
        };

        var @event = new OnderhoudsopdrachtAfgerond(Guid.NewGuid())
        {
            AutoId = testAuto.Id,
            Kenteken = "",
            NaamEigenaar = "",
            Kilometerstand = 0,
            Keuringsdatum = default,
        };
        
        // Act
        await sut.PublishAsync("GarageJolusv.OnderhoudService.OnderhoudsopdrachtAfgerond.Apk", @event);

        // Assert
        Assert.True(_messageReceivedEvent.Wait(10000));
        Assert.NotNull(autoStatusChanged);
        Assert.Equal(@event.CorrelationId, autoStatusChanged.CorrelationId);
        Assert.Equal(testAuto.Id, autoStatusChanged.AutoId);
        Assert.Equal(ApiStatus.KlaarGemeld, autoStatusChanged.Status);
    }

    [Fact]
    public async Task HandleOnderhoudAfgerondStandaard_ShouldUpdateDatabaseAndPublishEvent()
    {
        // Arrange
        using var scope = _autoAdministratie.App.Services.CreateScope();
        await using var autoAdministratieContext = scope.ServiceProvider.GetRequiredService<AutoAdministratieContext>();
        var testAuto = new Auto
        {
            NaamBestuurder = "Test",
            Kenteken = "123456",
            Telefoonnummer = "0612345678",
            Adres = "adres",
            Status = AutoStatus.InOnderhoudGenomen
        };
        
        autoAdministratieContext.Autos.Add(testAuto);
        await autoAdministratieContext.SaveChangesAsync();
        var sut = ActivatorUtilities.GetServiceOrCreateInstance<INijntjePublisher>(scope.ServiceProvider);
        
        AutoStatusChanged? autoStatusChanged = null;

        _eventListener.AutoStatusChangedReceived += (args) =>
        {
            autoStatusChanged = args;
            _messageReceivedEvent.Set();
        };

        var @event = new OnderhoudsopdrachtAfgerond(Guid.NewGuid())
        {
            AutoId = testAuto.Id,
            Kenteken = "",
            NaamEigenaar = "",
            Kilometerstand = 0,
            Keuringsdatum = default,
        };
        
        // Act
        await sut.PublishAsync("GarageJolusv.OnderhoudService.OnderhoudsopdrachtAfgerond.Standaard", @event);

        // Assert
        Assert.True(_messageReceivedEvent.Wait(10000));
        Assert.NotNull(autoStatusChanged);
        Assert.Equal(@event.CorrelationId, autoStatusChanged.CorrelationId);
        Assert.Equal(testAuto.Id, autoStatusChanged.AutoId);
        Assert.Equal(ApiStatus.Afgemeld, autoStatusChanged.Status);
    }

    [Fact]
    public async Task HandleKeuringRegistratieAfgerond_WithSteekproef_ShouldUpdateDatabaseAndPublishEvent()
    {
        // Arrange
        using var scope = _autoAdministratie.App.Services.CreateScope();
        await using var autoAdministratieContext = scope.ServiceProvider.GetRequiredService<AutoAdministratieContext>();
        var testAuto = new Auto
        {
            NaamBestuurder = "Test",
            Kenteken = "123456",
            Telefoonnummer = "0612345678",
            Adres = "adres",
            Status = AutoStatus.KlaarGemeld
        };
        
        autoAdministratieContext.Autos.Add(testAuto);
        await autoAdministratieContext.SaveChangesAsync();
        var sut = ActivatorUtilities.GetServiceOrCreateInstance<INijntjePublisher>(scope.ServiceProvider);
        
        AutoStatusChanged? autoStatusChanged = null;

        _eventListener.AutoStatusChangedReceived += (args) =>
        {
            autoStatusChanged = args;
            _messageReceivedEvent.Set();
        };

        var @event = new KeuringRegistratieAfgerond(Guid.NewGuid())
        {
            AutoId = testAuto.Id,
            HasSteekproef = true
        };
        
        // Act
        await sut.PublishAsync("GarageJolusv.RdwIntegratie.KeuringRegistratieAfgerond", @event);

        // Assert
        Assert.True(_messageReceivedEvent.Wait(10000));
        Assert.NotNull(autoStatusChanged);
        Assert.Equal(@event.CorrelationId, autoStatusChanged.CorrelationId);
        Assert.Equal(testAuto.Id, autoStatusChanged.AutoId);
        Assert.Equal(ApiStatus.InSteekProef, autoStatusChanged.Status);
    }

    [Fact]
    public async Task HandleKeuringRegistratieAfgerond_WithoutSteekproef_ShouldUpdateDatabaseAndPublishEvent()
    {
        // Arrange
        using var scope = _autoAdministratie.App.Services.CreateScope();
        await using var autoAdministratieContext = scope.ServiceProvider.GetRequiredService<AutoAdministratieContext>();
        var testAuto = new Auto
        {
            NaamBestuurder = "Test",
            Kenteken = "123456",
            Telefoonnummer = "0612345678",
            Adres = "adres",
            Status = AutoStatus.KlaarGemeld
        };
        
        autoAdministratieContext.Autos.Add(testAuto);
        await autoAdministratieContext.SaveChangesAsync();
        var sut = ActivatorUtilities.GetServiceOrCreateInstance<INijntjePublisher>(scope.ServiceProvider);
        
        AutoStatusChanged? autoStatusChanged = null;

        _eventListener.AutoStatusChangedReceived += (args) =>
        {
            autoStatusChanged = args;
            _messageReceivedEvent.Set();
        };

        var @event = new KeuringRegistratieAfgerond(Guid.NewGuid())
        {
            AutoId = testAuto.Id,
            HasSteekproef = false
        };
        
        // Act
        await sut.PublishAsync("GarageJolusv.RdwIntegratie.KeuringRegistratieAfgerond", @event);

        // Assert
        Assert.True(_messageReceivedEvent.Wait(10000));
        Assert.NotNull(autoStatusChanged);
        Assert.Equal(@event.CorrelationId, autoStatusChanged.CorrelationId);
        Assert.Equal(testAuto.Id, autoStatusChanged.AutoId);
        Assert.Equal(ApiStatus.Afgemeld, autoStatusChanged.Status);
    }
}

[EventListener]
public class AutoStatusListenerTestsEventListener
{
    public event Action<AutoStatusChanged>? AutoStatusChangedReceived;
    
    [Handler("GarageJolusv.AutoAdministratieService.AutoStatusChanged.Aangemeld")]
    public void HandleAutoStatusChangedAangemeld(AutoStatusChanged @event)
    {
        AutoStatusChangedReceived?.Invoke(@event);
    }
    
    [Handler("GarageJolusv.AutoAdministratieService.AutoStatusChanged.InOnderhoudGenomen")]
    public void HandleAutoStatusChangedInOnderhoudGenomen(AutoStatusChanged @event)
    {
        AutoStatusChangedReceived?.Invoke(@event);
    }
    
    [Handler("GarageJolusv.AutoAdministratieService.AutoStatusChanged.KlaarGemeld")]
    public void HandleAutoStatusChangedKlaarGemeld(AutoStatusChanged @event)
    {
        AutoStatusChangedReceived?.Invoke(@event);
    }
    
    [Handler("GarageJolusv.AutoAdministratieService.AutoStatusChanged.InSteekProef")]
    public void HandleAutoStatusChangedInSteekProef(AutoStatusChanged @event)
    {
        AutoStatusChangedReceived?.Invoke(@event);
    }
    
    [Handler("GarageJolusv.AutoAdministratieService.AutoStatusChanged.Afgemeld")]
    public void HandleAutoStatusChangedAfgemeld(AutoStatusChanged @event)
    {
        AutoStatusChangedReceived?.Invoke(@event);
    }
    
    [Handler("GarageJolusv.AutoAdministratieService.AutoStatusChanged.BestuurderGebeld")]
    public void HandleAutoStatusChangedBestuurderGebeld(AutoStatusChanged @event)
    {
        AutoStatusChangedReceived?.Invoke(@event);
    }
    
    [Handler("GarageJolusv.AutoAdministratieService.AutoStatusChanged.Opgehaald")]
    public void HandleAutoStatusChangedOpgehaald(AutoStatusChanged @event)
    {
        AutoStatusChangedReceived?.Invoke(@event);
    }
    
    [Handler("GarageJolusv.AutoAdministratieService.AutoStatusChanged.InSysteem")]
    public void HandleAutoStatusChangedInSysteem(AutoStatusChanged @event)
    {
        AutoStatusChangedReceived?.Invoke(@event);
    }
}