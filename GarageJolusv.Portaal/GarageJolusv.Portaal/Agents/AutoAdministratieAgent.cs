using Flurl;
using Flurl.Http;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Models;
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
            Telefoonnummer = opdracht.Telefoonnummer,
            Kilometerstand = (uint) opdracht.Kilometerstand,
            Merk = opdracht.Merk,
            Type = opdracht.Type,
            MotorType = opdracht.MotorType!.Value,
            Onderhoudsomschrijving = opdracht.Onderhoudsomschrijving,
            IsApkKeuring = opdracht.IsApkKeuring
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

    public async Task<bool> SetAutoBestuurderGebeld(Guid id)
    {
        try
        {
            await _baseUrl
                .AppendPathSegment(id)
                .AppendPathSegment("BestuurderGebeld")
                .PostAsync();
            return true;
        }
        catch (FlurlHttpException e)
        {
            if (e.StatusCode == null)
            {
                logger.LogError("No Connection was able to be made to {}", e.Call.Request.Url);
            }
            else
            {
                logger.LogError(e.Message);
            }
            return false;
        }
    }

    public async Task<bool> SetAutoOpgehaald(Guid id)
    {
        try
        {
            await _baseUrl
                .AppendPathSegment(id)
                .AppendPathSegment("Opgehaald")
                .PostAsync();
            return true;
        }
        catch (FlurlHttpException e)
        {
            if (e.StatusCode == null)
            {
                logger.LogError("No Connection was able to be made to {}", e.Call.Request.Url);
            }
            else
            {
                logger.LogError(e.Message);
            }
            return false;
        }
    }
}