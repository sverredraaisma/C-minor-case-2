using Flurl.Http.Testing;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Models;
using GarageJolusv.Portaal.Agents;
using Microsoft.Extensions.Logging;
using Moq;

namespace GarageJolusv.Portaal.Test.Agents;

public class LeaseBedrijfAgentTests : IDisposable
{
    private readonly HttpTest _httpTest = new();
    private readonly Mock<ILogger<LeaseBedrijfAgent>> _loggerMock = new();

    private readonly LeaseBedrijfAgent _agent;

    public LeaseBedrijfAgentTests()
    {
        _agent = new LeaseBedrijfAgent(
            new AgentUrl<LeaseBedrijfAgent>("https://test.com/api"),
            _loggerMock.Object);
    }

    public void Dispose()
    {
        _httpTest.Dispose();
    }
    
    [Fact]
    public async Task GetAllLeaseBedrijvenAsync_ShouldReturnLeaseBedrijven()
    {
        // Arrange
        var autos = new List<LeaseBedrijf>
        {
            new()
            {
                Id = Guid.NewGuid(), 
                Naam = "<NAME>",
                Telefoonnummer = "0612345678",
                Adres = "adres"
            }
        };
        
        _httpTest.RespondWithJson(autos);
        
        // Act
        var result = await _agent.GetAllLeaseBedrijvenAsync();
        
        // Assert
        _httpTest.ShouldHaveCalled("https://test.com/api/GetAll")
            .WithVerb(HttpMethod.Get)
            .Times(1);
        Assert.Equivalent(autos, result);
    }
    
    [Fact]
    public async Task GetAllLeaseBedrijvenAsync_ShouldReturnEmptyList_WhenNoneAreFound()
    {
        // Arrange
        _httpTest.RespondWithJson(new List<LeaseBedrijf>());
        
        // Act
        var result = await _agent.GetAllLeaseBedrijvenAsync();
        
        // Assert
        Assert.Empty(result);
    }
    
    [Fact]
    public async Task GetAllLeaseBedrijvenAsync_ShouldReturnEmptyList_WhenExceptionIsThrown()
    {
        // Arrange
        _httpTest.RespondWithJson(new List<LeaseBedrijf>
        {
            new()
            {
                Id = Guid.NewGuid(), 
                Naam = "<NAME>",
                Telefoonnummer = "0612345678",
                Adres = "adres"
            }
        }, 500);
        
        // Act
        var result = await _agent.GetAllLeaseBedrijvenAsync();
        
        // Assert
        Assert.Empty(result);
    }
}