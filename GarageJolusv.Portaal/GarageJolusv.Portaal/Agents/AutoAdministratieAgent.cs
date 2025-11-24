using Flurl;
using Flurl.Http;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Commands;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Commands.Onderhoudsopdracht;
using GarageJolusv.Portaal.Models.Administratie;

namespace GarageJolusv.Portaal.Agents;

public class AutoAdministratieAgent(
    AgentUrl<AutoAdministratieAgent> agentUrl,
    ILogger<AutoAdministratieAgent> logger) : IAutoAdministratieAgent
{
    private readonly string _baseUrl = agentUrl.Url;
    
    public async Task<CreateOnderhoudsopdrachtResponse> CreateOnderhoudsopdracht(Onderhoudsopdracht opdracht)
    {
        var command = new CreateOnderhoudsopdracht
        {
            Kenteken = opdracht.Kenteken,
            NaamEigenaar = opdracht.NaamEigenaar,
            Kilometerstand = (uint) opdracht.Kilometerstand
        };

        try
        {
            var response = await _baseUrl
                .AppendPathSegment("CreateOnderhoudsopdracht")
                .PostJsonAsync(command);
            return await response.GetJsonAsync<CreateOnderhoudsopdrachtResponse>();
        }
        catch (FlurlHttpException e)
        {
            if (e.StatusCode == null)
            {
                logger.LogError("No Connection was able to be made to {}", e.Call.Request.Url);
                return new CreateOnderhoudsopdrachtResponse
                {
                    Message = "No Connection was able to be made to the Server",
                    Success = false
                };
            }
            
            var error = await e.GetResponseJsonAsync<Error>();
            return new CreateOnderhoudsopdrachtResponse
            {
                Message = error.ErrorMessage,
                Success = false
            };
        }
    }

    public async Task<IEnumerable<Auto>> GetAllAutosOpTerrein()
    {
        try
        {
            return await _baseUrl
                .AppendPathSegment("GetAutosOpTerrein")
                .GetJsonAsync<IEnumerable<Auto>>();
        }
        catch (FlurlHttpException e)
        {
            logger.LogError(e.Message);
            return [];
        }
    }
}