using Flurl.Http.Testing;
using GarageJolusv.CommunicationModels.OnderhoudService.Commands;
using GarageJolusv.CommunicationModels.OnderhoudService.Models;
using GarageJolusv.Portaal.Agents;
using GarageJolusv.Portaal.Models.Onderhoud;
using Microsoft.Extensions.Logging;
using Moq;

namespace GarageJolusv.Portaal.Test.Agents;

public class OnderhoudAgentTests : IDisposable
{
    private readonly HttpTest _httpTest = new();
    private readonly Mock<ILogger<OnderhoudAgent>> _loggerMock = new();
    private readonly OnderhoudAgent _agent;

    public OnderhoudAgentTests()
    {
        _agent = new OnderhoudAgent(
            new AgentUrl<OnderhoudAgent>("https://test.com/api"),
            _loggerMock.Object);
    }

    public void Dispose()
    {
        _httpTest.Dispose();
    }

    [Fact]
    public async Task GetAllOnderhoudsopdrachtenAsync_ShouldCallCorrectEndpoint()
    {
        // Arrange
        var opdrachten = new List<Onderhoudsopdracht>();
        _httpTest.RespondWithJson(opdrachten);

        // Act
        await _agent.GetAllOnderhoudsopdrachtenAsync();

        // Assert
        _httpTest.ShouldHaveCalled("https://test.com/api/Onderhoudsopdracht")
            .WithVerb(HttpMethod.Get)
            .Times(1);
    }

    [Fact]
    public async Task GetAllOnderhoudsopdrachtenAsync_ShouldReturnOnderhoudsopdrachten()
    {
        // Arrange
        var opdrachten = new List<Onderhoudsopdracht>
        {
            new()
            {
                AutoId = Guid.NewGuid(),
                Kenteken = "AA-123-BB",
                NaamEigenaar = "John Doe",
                Kilometerstand = 50000
            },
            new()
            {
                AutoId = Guid.NewGuid(),
                Kenteken = "CC-456-DD",
                NaamEigenaar = "Jane Smith",
                Kilometerstand = 75000
            }
        };

        _httpTest.RespondWithJson(opdrachten);

        // Act
        var result = await _agent.GetAllOnderhoudsopdrachtenAsync();

        // Assert
        Assert.Equivalent(opdrachten, result);
    }

    [Fact]
    public async Task GetAllOnderhoudsopdrachtenAsync_ShouldReturnEmptyList_WhenNoOpdrachtenAreFound()
    {
        // Arrange
        _httpTest.RespondWithJson(new List<Onderhoudsopdracht>());

        // Act
        var result = await _agent.GetAllOnderhoudsopdrachtenAsync();

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetAllOnderhoudsopdrachtenAsync_ShouldReturnEmptyList_WhenExceptionIsThrown()
    {
        // Arrange
        _httpTest.RespondWithJson(new List<Onderhoudsopdracht>(), 500);

        // Act
        var result = await _agent.GetAllOnderhoudsopdrachtenAsync();

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetAllOnderhoudsopdrachtenAsync_ShouldLogError_WhenExceptionIsThrown()
    {
        // Arrange
        _httpTest.RespondWithJson(new List<Onderhoudsopdracht>(), 500);

        // Act
        await _agent.GetAllOnderhoudsopdrachtenAsync();

        // Assert
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => true),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception?, string>>((v, t) => true)),
            Times.Once);
    }

    [Fact]
    public async Task GetAllOnderhoudsopdrachtenAsync_ShouldReturnEmptyList_WhenNoConnectionCanBeMade()
    {
        // Arrange
        _httpTest.SimulateTimeout();

        // Act
        var result = await _agent.GetAllOnderhoudsopdrachtenAsync();

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task AfrondenOnderhoudsopdrachtAsync_ShouldCallCorrectEndpoint()
    {
        // Arrange
        var opdrachtId = Guid.NewGuid();
        _httpTest.RespondWith("OK");

        // Act
        await _agent.AfrondenOnderhoudsopdrachtAsync(opdrachtId);

        // Assert
        _httpTest.ShouldHaveCalled($"https://test.com/api/Onderhoudsopdracht/Afronden/{opdrachtId}")
            .WithVerb(HttpMethod.Post)
            .Times(1);
    }

    [Fact]
    public async Task AfrondenOnderhoudsopdrachtAsync_ShouldReturnTrue_WhenSuccessful()
    {
        // Arrange
        var opdrachtId = Guid.NewGuid();
        _httpTest.RespondWithJson(new Response { Message = "Success", Success = true }, 200);

        // Act
        var result = await _agent.AfrondenOnderhoudsopdrachtAsync(opdrachtId);

        // Assert
        Assert.True(result.Success);
    }

    [Fact]
    public async Task AfrondenOnderhoudsopdrachtAsync_ShouldReturnFalse_WhenExceptionIsThrown()
    {
        // Arrange
        var opdrachtId = Guid.NewGuid();
        _httpTest.RespondWith("Error", 500);

        // Act
        var result = await _agent.AfrondenOnderhoudsopdrachtAsync(opdrachtId);

        // Assert
        Assert.False(result.Success);
    }

    [Fact]
    public async Task AfrondenOnderhoudsopdrachtAsync_ShouldReturnFalse_WhenNoConnectionCanBeMade()
    {
        // Arrange
        var opdrachtId = Guid.NewGuid();
        _httpTest.SimulateTimeout();

        // Act
        var result = await _agent.AfrondenOnderhoudsopdrachtAsync(opdrachtId);

        // Assert
        Assert.False(result.Success);
    }

    [Fact]
    public async Task AfrondenOnderhoudsopdrachtAsync_ShouldLogError_WhenNoConnectionCanBeMade()
    {
        // Arrange
        var opdrachtId = Guid.NewGuid();
        _httpTest.SimulateTimeout();

        // Act
        await _agent.AfrondenOnderhoudsopdrachtAsync(opdrachtId);

        // Assert
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("No Connection was able to be made")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception?, string>>((v, t) => true)),
            Times.Once);
    }

    [Fact]
    public async Task StartenOnderhoudsopdrachtAsync_ShouldCallCorrectEndpoint()
    {
        // Arrange
        var autoId = Guid.NewGuid();    
        _httpTest.RespondWith("OK");

        // Act
        await _agent.StartenOnderhoudsopdrachtAsync(autoId, 123u);

        // Assert
        _httpTest.ShouldHaveCalled($"https://test.com/api/Onderhoudsopdracht/Starten/{autoId}")
            .WithVerb(HttpMethod.Post)
            .Times(1);
    }

    [Fact]
    public async Task StartenOnderhoudsopdrachtAsync_ShouldReturnTrue_WhenSuccessful()
    {
        // Arrange
        var autoId = Guid.NewGuid();
        _httpTest.RespondWithJson(new Response { Message = "Started", Success = true }, 200);

        // Act
        var result = await _agent.StartenOnderhoudsopdrachtAsync(autoId, 456u);

        // Assert
        Assert.True(result.Success);
    }

    [Fact]
    public async Task StartenOnderhoudsopdrachtAsync_ShouldReturnFalse_WhenExceptionIsThrown()
    {
        // Arrange
        var autoId = Guid.NewGuid();
        _httpTest.RespondWith("Error", 500);

        // Act
        var result = await _agent.StartenOnderhoudsopdrachtAsync(autoId, 789u);

        // Assert
        Assert.False(result.Success);
    }

    [Fact]
    public async Task StartenOnderhoudsopdrachtAsync_ShouldReturnFalse_WhenNoConnectionCanBeMade()
    {
        // Arrange
        var autoId = Guid.NewGuid();
        _httpTest.SimulateTimeout();

        // Act
        var result = await _agent.StartenOnderhoudsopdrachtAsync(autoId, 100u);

        // Assert
        Assert.False(result.Success);
    }

    [Fact]
    public async Task StartenOnderhoudsopdrachtAsync_ShouldLogError_WhenNoConnectionCanBeMade()
    {
        // Arrange
        var autoId = Guid.NewGuid();
        _httpTest.SimulateTimeout();

        // Act
        await _agent.StartenOnderhoudsopdrachtAsync(autoId, 200u);

        // Assert
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("No Connection was able to be made")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception?, string>>((v, t) => true)),
            Times.Once);
    }
}