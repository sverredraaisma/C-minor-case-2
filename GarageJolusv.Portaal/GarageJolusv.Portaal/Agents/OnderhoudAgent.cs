using Flurl;
using Flurl.Http;
using GarageJolusv.Portaal.Models.Onderhoud;

namespace GarageJolusv.Portaal.Agents;

public class OnderhoudAgent(
    AgentUrl<OnderhoudAgent> agentUrl,
    ILogger<OnderhoudAgent> logger) : IOnderhoudAgent
{
    private readonly string _baseUrl = agentUrl.Url;

    public async Task<IEnumerable<Onderhoudsopdracht>> GetAllOnderhoudsopdrachtenAsync()
    {
        try
        {
            return await _baseUrl
                .AppendPathSegment("Onderhoudsopdracht")
                .GetJsonAsync<IEnumerable<Onderhoudsopdracht>>();
        }
        catch (FlurlHttpException e)
        {
            logger.LogError(e, "Failed to retrieve onderhoudsopdrachten from {Url}", e.Call?.Request?.Url);
            return [];
        }
    }

    public async Task<bool> AfrondenOnderhoudsopdrachtAsync(Guid opdrachtId)
    {
        try
        {
            var response = await _baseUrl
                .AppendPathSegment("Onderhoudsopdracht/afronden/")
                .AppendPathSegment(opdrachtId)
                .PostAsync(null);

            return true;
        }
        catch (FlurlHttpException e)
        {
            if (e.StatusCode == null)
            {
                logger.LogError("No Connection was able to be made to {Url}", e.Call.Request.Url);
            }
            return false;
        }
    }
}