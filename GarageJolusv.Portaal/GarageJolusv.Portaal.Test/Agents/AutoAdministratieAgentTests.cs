using System.Text.Json;
using Flurl.Http.Testing;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Commands;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Commands.Onderhoudsopdracht;
using GarageJolusv.Portaal.Agents;
using GarageJolusv.Portaal.Models.Administratie;
using Microsoft.Extensions.Logging;
using Moq;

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
            NaamEigenaar = "<NAME>",
            Kilometerstand = 123456
        };
        var expectedCommand = new CreateOnderhoudsopdracht
        {
            Kenteken = "123456789",
            NaamEigenaar = "<NAME>",
            Kilometerstand = 123456
        };
        
        // Act
        await _agent.CreateOnderhoudsopdracht(opdracht);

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
        var response = await _agent.CreateOnderhoudsopdracht(new Onderhoudsopdracht());
        
        // Assert
        Assert.Equal(responseObject, response);
    }

    [Fact]
    public async Task CreateOnderhoudsopdracht_ShouldReturnErrorResponse_WhenNoConnectionCanBeMade()
    {
        // Arrange
        _httpTest.SimulateTimeout();
        
        // Act
        var response = await _agent.CreateOnderhoudsopdracht(new Onderhoudsopdracht());
        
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
        var response = await _agent.CreateOnderhoudsopdracht(new Onderhoudsopdracht());
        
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
            new() {Id = Guid.NewGuid(), NaamEigenaar = "<NAME>", Kenteken = "123456789", Status = AutoStatus.InSysteem}
        };
        
        _httpTest.RespondWithJson(autos);
        
        // Act
        var result = await _agent.GetAllAutosOpTerrein();
        
        // Assert
        Assert.Equivalent(autos, result);
    }
    
    [Fact]
    public async Task GetAllAutosOpTerrein_ShouldReturnEmptyList_WhenNoAutosAreFound()
    {
        // Arrange
        _httpTest.RespondWithJson(new List<Auto>());
        
        // Act
        var result = await _agent.GetAllAutosOpTerrein();
        
        // Assert
        Assert.Empty(result);
    }
    
    [Fact]
    public async Task GetAllAutosOpTerrein_ShouldReturnEmptyList_WhenExceptionIsThrown()
    {
        // Arrange
        _httpTest.RespondWithJson(new List<Auto>
            {
                new() {Id = Guid.NewGuid(), NaamEigenaar = "<NAME>", Kenteken = "123456789", Status = AutoStatus.InSysteem}
            }, 500);
        
        // Act
        var result = await _agent.GetAllAutosOpTerrein();
        
        // Assert
        Assert.Empty(result);
    }
}