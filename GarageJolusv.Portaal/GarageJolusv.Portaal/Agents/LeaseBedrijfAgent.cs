using Flurl;
using Flurl.Http;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Models;

namespace GarageJolusv.Portaal.Agents;

public class LeaseBedrijfAgent(
    AgentUrl<LeaseBedrijfAgent> agentUrl,
    ILogger<LeaseBedrijfAgent> logger) : ILeaseBedrijfAgent
{
    private readonly string _baseUrl = agentUrl.Url;
    
    public async Task<IEnumerable<LeaseBedrijf>> GetAllLeaseBedrijvenAsync()
    {
        try
        {
            return await _baseUrl
                .AppendPathSegment("GetAll")
                .GetJsonAsync<IEnumerable<LeaseBedrijf>>();
        }
        catch (FlurlHttpException e)
        {
            logger.LogError(e.Message);
            return [];
        }
    }
}