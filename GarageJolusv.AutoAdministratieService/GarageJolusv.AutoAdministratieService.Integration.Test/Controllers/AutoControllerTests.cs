
using GarageJolusv.AutoAdministratieService.Controllers;
using GarageJolusv.AutoAdministratieService.EFMappings;
using GarageJolusv.AutoAdministratieService.Integration.Test.TestTools;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Commands.Onderhoudsopdracht;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Events;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Models;
using Microsoft.Extensions.DependencyInjection;
using Nijntje.Builder;
using ApiStatus = GarageJolusv.CommunicationModels.AutoAdministratieService.Models.AutoStatus;
using Auto = GarageJolusv.AutoAdministratieService.Models.Auto;
using AutoStatus = GarageJolusv.AutoAdministratieService.Models.AutoStatus;
using LeaseBedrijf = GarageJolusv.AutoAdministratieService.Models.LeaseBedrijf;

namespace GarageJolusv.AutoAdministratieService.Integration.Test.Controllers;

public class AutoControllerTests: IAsyncLifetime
{
    private readonly AutoAdministratieHelper _autoAdministratie = new();
    private readonly ManualResetEventSlim _messageReceivedEvent = new(false);
    private readonly AutoControllerTestsEventListener _eventListener = new();
    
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
    public async Task SteekproefUitgevoerd_ShouldUpdateDatabaseAndPublishEvent()
    {
        // Arrange
        using var scope = _autoAdministratie.App.Services.CreateScope();
        var autoAdministratieContext = scope.ServiceProvider.GetRequiredService<AutoAdministratieContext>();
        var testAuto = new Auto
        {
            NaamBestuurder = "Test",
            Kenteken = "123456",
            Telefoonnummer = "0612345678",
            Adres = "adres",
            Status = AutoStatus.InSysteem
        };
        
        autoAdministratieContext.Autos.Add(testAuto);
        await autoAdministratieContext.SaveChangesAsync();
        var sut = ActivatorUtilities.GetServiceOrCreateInstance<AutoController>(scope.ServiceProvider);
        
        AutoStatusChanged? autoStatusChanged = null;

        _eventListener.AutoStatusChangedReceived += (args) =>
        {
            autoStatusChanged = args;
            _messageReceivedEvent.Set();
        };
        
        // Act
        await sut.SteekproefUitgevoerd(testAuto.Id);

        // Assert
        Assert.True(_messageReceivedEvent.Wait(10000));
        Assert.Equal(AutoStatus.Afgemeld, testAuto.Status);
        Assert.NotNull(autoStatusChanged);
        Assert.Equal(testAuto.Id, autoStatusChanged.AutoId);
        Assert.Equal(ApiStatus.Afgemeld, autoStatusChanged.Status);
    }

    [Fact]
    public async Task AutoBestuurderGebeld_ShouldUpdateDatabaseAndPublishEvent()
    {
        // Arrange
        using var scope = _autoAdministratie.App.Services.CreateScope();
        var autoAdministratieContext = scope.ServiceProvider.GetRequiredService<AutoAdministratieContext>();
        var testAuto = new Auto
        {
            NaamBestuurder = "Test",
            Kenteken = "123456",
            Telefoonnummer = "0612345678",
            Adres = "adres",
            Status = AutoStatus.InSysteem
        };
        
        autoAdministratieContext.Autos.Add(testAuto);
        await autoAdministratieContext.SaveChangesAsync();
        var sut = ActivatorUtilities.GetServiceOrCreateInstance<AutoController>(scope.ServiceProvider);
        
        AutoStatusChanged? autoStatusChanged = null;

        _eventListener.AutoStatusChangedReceived += (args) =>
        {
            autoStatusChanged = args;
            _messageReceivedEvent.Set();
        };
        
        // Act
        await sut.AutoBestuurderGebeld(testAuto.Id);

        // Assert
        Assert.True(_messageReceivedEvent.Wait(10000));
        Assert.Equal(AutoStatus.BestuurderGebeld, testAuto.Status);
        Assert.NotNull(autoStatusChanged);
        Assert.Equal(testAuto.Id, autoStatusChanged.AutoId);
        Assert.Equal(ApiStatus.BestuurderGebeld, autoStatusChanged.Status);
    }

    [Fact]
    public async Task AutoOpgehaald_ShouldUpdateDatabaseAndPublishEvent()
    {
        // Arrange
        using var scope = _autoAdministratie.App.Services.CreateScope();
        var autoAdministratieContext = scope.ServiceProvider.GetRequiredService<AutoAdministratieContext>();
        var testAuto = new Auto
        {
            NaamBestuurder = "Test",
            Kenteken = "123456",
            Telefoonnummer = "0612345678",
            Adres = "adres",
            Status = AutoStatus.BestuurderGebeld
        };
        
        autoAdministratieContext.Autos.Add(testAuto);
        await autoAdministratieContext.SaveChangesAsync();
        var sut = ActivatorUtilities.GetServiceOrCreateInstance<AutoController>(scope.ServiceProvider);
        
        AutoStatusChanged? autoStatusChanged = null;

        _eventListener.AutoStatusChangedReceived += (args) =>
        {
            autoStatusChanged = args;
            _messageReceivedEvent.Set();
        };
        
        // Act
        await sut.AutoOpgehaald(testAuto.Id);

        // Assert
        Assert.True(_messageReceivedEvent.Wait(10000));
        Assert.Equal(AutoStatus.InSysteem, testAuto.Status);
        Assert.NotNull(autoStatusChanged);
        Assert.Equal(testAuto.Id, autoStatusChanged.AutoId);
        Assert.Equal(ApiStatus.InSysteem, autoStatusChanged.Status);
    }

    [Fact]
    public async Task CreateOnderhoudsopdracht_ShouldUpdateDatabaseAndPublishEvents()
    {
        // Arrange
        using var scope = _autoAdministratie.App.Services.CreateScope();
        var autoAdministratieContext = scope.ServiceProvider.GetRequiredService<AutoAdministratieContext>();
        var sut = ActivatorUtilities.GetServiceOrCreateInstance<AutoController>(scope.ServiceProvider);
        var leaseBedrijfId = Guid.NewGuid();
        
        var command = new CreateOnderhoudsopdracht
        {
            Kenteken = "12-34-56",
            NaamEigenaar = "Luuk",
            Adres = "adres",
            Telefoonnummer = "061234567",
            Kilometerstand = 123,
            Merk = "Honda",
            Type = "cb500x",
            MotorType = MotorTypes.Benzine,
            Onderhoudsomschrijving = "Onderhoudsomschijving",
            IsApkKeuring = false,
            LeaseBedrijfId = leaseBedrijfId
        };

        autoAdministratieContext.LeaseBedrijven.Add(new LeaseBedrijf
        {
            Adres = "adres bedrijf",
            Id = leaseBedrijfId,
            Naam = "Test bedrijf",
            Telefoonnummer = "08001234"
        });
        await autoAdministratieContext.SaveChangesAsync();
        
        AutoStatusChanged? autoStatusChanged = null;
        OnderhoudsopdrachtSubmitted? onderhoudsopdrachtSubmitted = null;

        _eventListener.AutoStatusChangedReceived += (args) =>
        {
            autoStatusChanged = args;
            if (onderhoudsopdrachtSubmitted != null) _messageReceivedEvent.Set();
        };

        _eventListener.OnderhoudsopdrachtSubmittedReceived += (args) =>
        {
            onderhoudsopdrachtSubmitted = args;
            if (autoStatusChanged != null) _messageReceivedEvent.Set();
        };
        
        // Act
        var response = await sut.CreateOnderhoudsopdracht(command);

        var testAuto = autoAdministratieContext.Autos.SingleOrDefault(a => a.Kenteken == command.Kenteken);
        
        // Assert
        Assert.True(_messageReceivedEvent.Wait(10000));
        Assert.True(response.Success);
        
        Assert.NotNull(testAuto);
        Assert.Equal(AutoStatus.Aangemeld, testAuto.Status);
        Assert.Equal("061234567", testAuto.Telefoonnummer);
        Assert.Equal("adres", testAuto.Adres);
        Assert.Equal("Luuk", testAuto.NaamBestuurder);
        Assert.Equal("12-34-56", testAuto.Kenteken);
        
        Assert.NotNull(onderhoudsopdrachtSubmitted);
        Assert.Equal(testAuto.Id, onderhoudsopdrachtSubmitted.AutoId);
        Assert.Equal(command.Kilometerstand, onderhoudsopdrachtSubmitted.Kilometerstand);
        Assert.Equal(command.Merk, onderhoudsopdrachtSubmitted.Merk);
        Assert.Equal(command.Type, onderhoudsopdrachtSubmitted.Type);
        Assert.Equal(command.Onderhoudsomschrijving, onderhoudsopdrachtSubmitted.Onderhoudsomschrijving);
        Assert.Equal(command.IsApkKeuring, onderhoudsopdrachtSubmitted.IsApkKeuring);
        Assert.Equal("08001234", onderhoudsopdrachtSubmitted.Telefoonnummer);
        Assert.Equal("Test bedrijf", onderhoudsopdrachtSubmitted.NaamEigenaar);
        
        Assert.NotNull(autoStatusChanged);
        Assert.Equal(testAuto.Id, autoStatusChanged.AutoId);
        Assert.Equal(ApiStatus.Aangemeld, autoStatusChanged.Status);
    }
}

[EventListener]
public class AutoControllerTestsEventListener
{
    public event Action<OnderhoudsopdrachtSubmitted>? OnderhoudsopdrachtSubmittedReceived;
    
    [Handler("GarageJolusv.AutoAdministratieService.OnderhoudsopdrachtSubmitted")]
    public void HandleOnderhoudsopdrachtGestart(OnderhoudsopdrachtSubmitted @event)
    {
        OnderhoudsopdrachtSubmittedReceived?.Invoke(@event);
    }
    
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