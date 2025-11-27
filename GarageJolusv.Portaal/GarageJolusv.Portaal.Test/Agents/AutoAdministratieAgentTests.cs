using System.Text.Json;
using Flurl.Http.Testing;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Models;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Commands.Onderhoudsopdracht;
using GarageJolusv.Portaal.Agents;
using GarageJolusv.Portaal.Models.Administratie;
using Microsoft.Extensions.Logging;
using Moq;
using Auto = GarageJolusv.CommunicationModels.AutoAdministratieService.Models.Auto;
using AutoStatus = GarageJolusv.CommunicationModels.AutoAdministratieService.Models.AutoStatus;

namespace GarageJolusv.Portaal.Test.Agents;

public class AutoAdministratieAgentTests : IDisposable
{
    private readonly HttpTest _httpTest = new();
    private readonly Mock<ILogger<AutoAdministratieAgent>> _loggerMock = new();

    private readonly AutoAdministratieAgent _agent;
    
    public AutoAdministratieAgentTests()
    {
        _agent = new AutoAdministratieAgent(
            new AgentUrl<AutoAdministratieAgent>("https://test.com/api"),
            _loggerMock.Object);
    }
    
    public void Dispose()
    {
        _httpTest.Dispose();
    }
    
    [Fact]
    public async Task CreateOnderhoudsopdracht_ShouldSendOpdrachtDataToCorrectEndpoint()
    {
        // Arrange
        var opdracht = new Onderhoudsopdracht
        {
            Kenteken = "123456789",
            NaamBestuurder = "<NAME>",
            Kilometerstand = 123456,
            Telefoonnummer = "0612345678",
            Merk = "Merk",
            Type = "Type",
            MotorType = MotorTypes.Elektrisch,
            Onderhoudsomschrijving = "Onderhoudsomschrijving",
            IsApkKeuring = true,
            Adres = "adres",
            LeaseBedrijfId = null,
        };
        var expectedCommand = new CreateOnderhoudsopdracht
        {
            Kenteken = "123456789",
            NaamEigenaar = "<NAME>",
            Kilometerstand = 123456,
            Telefoonnummer = "0612345678",
            Merk = "Merk",
            Type = "Type",
            MotorType = MotorTypes.Elektrisch,
            Onderhoudsomschrijving = "Onderhoudsomschrijving",
            IsApkKeuring = true,
            Adres = "adres",
            LeaseBedrijfId = null,
        };
        
        // Act
        await _agent.CreateOnderhoudsopdrachtAsync(opdracht);

        // Assert
        _httpTest.ShouldHaveCalled("https://test.com/api/CreateOnderhoudsopdracht")
            .WithVerb(HttpMethod.Post)
            .WithRequestBody(JsonSerializer.Serialize(expectedCommand))
            .Times(1);
    }

    [Fact]
    public async Task CreateOnderhoudsopdracht_ShouldReturnOpdrachtResponse()
    {
        // Arrange
        var responseObject = new CreateOnderhoudsopdrachtResponse()
        {
            Message = "Opdracht is aangemaakt",
            Success = true
        };
        
        _httpTest
            .RespondWithJson(responseObject);
        
        // Act
        var response = await _agent.CreateOnderhoudsopdrachtAsync(new Onderhoudsopdracht{MotorType = MotorTypes.Benzine});
        
        // Assert
        Assert.Equal(responseObject, response);
    }

    [Fact]
    public async Task CreateOnderhoudsopdracht_ShouldReturnErrorResponse_WhenNoConnectionCanBeMade()
    {
        // Arrange
        _httpTest.SimulateTimeout();
        
        // Act
        var response = await _agent.CreateOnderhoudsopdrachtAsync(new Onderhoudsopdracht{MotorType = MotorTypes.Benzine});
        
        // Assert
        Assert.Equal("No Connection was able to be made to the Server", response.Message);
        Assert.False(response.Success);
    }

    [Fact]
    public async Task CreateOnderhoudsopdracht_ShouldReturnErrorResponse_WhenErrorResponseIsReceived()
    {
        // Arrange
        _httpTest.RespondWithJson(new Error
        {
            ErrorMessage = "errorMessage",
            ErrorCode = "errorCode"
        }, 404);
        
        // Act
        var response = await _agent.CreateOnderhoudsopdrachtAsync(new Onderhoudsopdracht{MotorType = MotorTypes.Benzine});
        
        // Assert
        Assert.Equal("errorMessage", response.Message);
        Assert.False(response.Success);
    }
    
    [Fact]
    public async Task GetAllAutosOpTerrein_ShouldReturnAutos()
    {
        // Arrange
        var autos = new List<Auto>
        {
            new()
            {
                Id = Guid.NewGuid(), 
                NaamBestuurder = "<NAME>", 
                Kenteken = "123456789", 
                Status = AutoStatus.InSysteem,
                Telefoonnummer = "0612345678",
                Adres = "adres"
            }
        };
        
        _httpTest.RespondWithJson(autos);
        
        // Act
        var result = await _agent.GetAllAutosOpTerreinAsync();
        
        // Assert
        _httpTest.ShouldHaveCalled("https://test.com/api/GetAutosOpTerrein")
            .WithVerb(HttpMethod.Get)
            .Times(1);
        Assert.Equivalent(autos, result);
    }
    
    [Fact]
    public async Task GetAllAutosOpTerrein_ShouldReturnEmptyList_WhenNoAutosAreFound()
    {
        // Arrange
        _httpTest.RespondWithJson(new List<Auto>());
        
        // Act
        var result = await _agent.GetAllAutosOpTerreinAsync();
        
        // Assert
        Assert.Empty(result);
    }
    
    [Fact]
    public async Task GetAllAutosOpTerrein_ShouldReturnEmptyList_WhenExceptionIsThrown()
    {
        // Arrange
        _httpTest.RespondWithJson(new List<Auto>
            {
                new()
                {
                    Id = Guid.NewGuid(), 
                    NaamBestuurder = "<NAME>", 
                    Kenteken = "123456789", 
                    Status = AutoStatus.InSysteem,
                    Telefoonnummer = "0612345678",
                    Adres = "adres"
                }
            }, 500);
        
        // Act
        var result = await _agent.GetAllAutosOpTerreinAsync();
        
        // Assert
        Assert.Empty(result);
    }
    
    [Fact]
    public async Task SetAutoBestuurderGebeld_ShouldCallCorrectEndpoint_AndReturnSuccess()
    {
        // Arrange
        var autoId = Guid.NewGuid();
        
        // Act
        var result = await _agent.SetAutoBestuurderGebeldAsync(autoId);
        
        // Assert
        _httpTest.ShouldHaveCalled($"https://test.com/api/{autoId}/BestuurderGebeld")
            .WithVerb(HttpMethod.Post)
            .Times(1);
        Assert.True(result);
    }
    
    [Fact]
    public async Task SetAutoOpgehaald_ShouldCallCorrectEndpoint_AndReturnSuccess()
    {
        // Arrange
        var autoId = Guid.NewGuid();
        
        // Act
        var result = await _agent.SetAutoOpgehaaldAsync(autoId);
        
        // Assert
        _httpTest.ShouldHaveCalled($"https://test.com/api/{autoId}/Opgehaald")
            .WithVerb(HttpMethod.Post)
            .Times(1);
        Assert.True(result);
    }
    
    [Fact]
    public async Task SetSteekproefUitgevoerdAsync_ShouldCallCorrectEndpoint_AndReturnSuccess()
    {
        // Arrange
        var autoId = Guid.NewGuid();
        
        // Act
        var result = await _agent.SetSteekproefUitgevoerdAsync(autoId);
        
        // Assert
        _httpTest.ShouldHaveCalled($"https://test.com/api/{autoId}/SteekproefUitgevoerd")
            .WithVerb(HttpMethod.Post)
            .Times(1);
        Assert.True(result);
    }
    
    [Fact]
    public async Task SetAutoBestuurderGebeld_ShouldReturnFalse_WhenNoConnection()
    {
        // Arrange
        _httpTest.SimulateTimeout();
        var autoId = Guid.NewGuid();
        
        // Act
        var result = await _agent.SetAutoBestuurderGebeldAsync(autoId);
        
        // Assert
        Assert.False(result);
    }
    
    [Fact]
    public async Task SetAutoOpgehaald_ShouldReturnFalse_WhenNoConnection()
    {
        // Arrange
        _httpTest.SimulateTimeout();
        var autoId = Guid.NewGuid();
        
        // Act
        var result = await _agent.SetAutoOpgehaaldAsync(autoId);
        
        // Assert
        Assert.False(result);
    }
    
    [Fact]
    public async Task SetSteekproefUitgevoerd_ShouldReturnFalse_WhenNoConnection()
    {
        // Arrange
        _httpTest.SimulateTimeout();
        var autoId = Guid.NewGuid();
        
        // Act
        var result = await _agent.SetSteekproefUitgevoerdAsync(autoId);
        
        // Assert
        Assert.False(result);
    }
    
    [Fact]
    public async Task SetAutoBestuurderGebeld_ShouldReturnFalse_WhenInvalidCode()
    {
        // Arrange
        _httpTest.RespondWith("", 404);
        var autoId = Guid.NewGuid();
        
        // Act
        var result = await _agent.SetAutoBestuurderGebeldAsync(autoId);
        
        // Assert
        Assert.False(result);
    }
    
    [Fact]
    public async Task SetAutoOpgehaald_ShouldReturnFalse_WhenInvalidCode()
    {
        // Arrange
        _httpTest.RespondWith("", 404);
        var autoId = Guid.NewGuid();
        
        // Act
        var result = await _agent.SetAutoOpgehaaldAsync(autoId);
        
        // Assert
        Assert.False(result);
    }
    
    [Fact]
    public async Task SetSteekproefUitgevoerdAsync_ShouldReturnFalse_WhenInvalidCode()
    {
        // Arrange
        _httpTest.RespondWith("", 404);
        var autoId = Guid.NewGuid();
        
        // Act
        var result = await _agent.SetSteekproefUitgevoerdAsync(autoId);
        
        // Assert
        Assert.False(result);
    }
}