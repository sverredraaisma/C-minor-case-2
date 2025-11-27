using Flurl;
using Flurl.Http;
using GarageJolusv.CommunicationModels.OnderhoudService.Commands;
using GarageJolusv.CommunicationModels.OnderhoudService.Models;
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
    
    public async Task<IEnumerable<Onderhoudsopdracht>> GetAllAfgerondeOnderhoudsopdrachtenAsync()
    {
        try
        {
            return await _baseUrl
                .AppendPathSegment("Onderhoudsopdracht/Afgerond")
                .GetJsonAsync<IEnumerable<Onderhoudsopdracht>>();
        }
        catch (FlurlHttpException e)
        {
            logger.LogError(e, "Failed to retrieve onderhoudsopdrachten from {Url}", e.Call?.Request?.Url);
            return [];
        }
    }

    public async Task<Onderhoudsopdracht> GetOnderhoudsopdrachtAsync(Guid id)
    {
        try
        {
            return await _baseUrl
                .AppendPathSegment("Onderhoudsopdracht")
                .AppendPathSegment(id)
                .GetJsonAsync<Onderhoudsopdracht>();
        }
        catch (FlurlHttpException e)
        {
            logger.LogError(e, "Failed to retrieve onderhoudsopdrachten from {Url}", e.Call?.Request?.Url);
            throw new Exception($"Failed to retrieve onderhoudsopdrachten from {id}", e);
        }
    }
    
    public async Task<Response> AfrondenOnderhoudsopdrachtAsync(Guid opdrachtId)
    {
        try
        {
            var response = await _baseUrl
                .AppendPathSegment("Onderhoudsopdracht/Afronden/")
                .AppendPathSegment(opdrachtId)
                .PostJsonAsync(null)
                .ReceiveJson<Response>();
            return response;
        }
        catch (FlurlHttpException e)
        {
            if (e.StatusCode == null)
            {
                logger.LogError("No Connection was able to be made to {Url}", e.Call.Request.Url);
                return new Response
                {
                    Success = false,
                    Message = "Geen verbinding met onderhoudsservice."
                };
            }

            logger.LogError(e, "Failed to afronden onderhoudsopdracht at {Url}", e.Call.Request.Url);
            return new Response
            {
                Success = false,
                Message = "Er is een fout opgetreden bij het afronden van de onderhoudsopdracht."
            };
        }
    }

    public async Task<Response> StartenOnderhoudsopdrachtAsync(Guid autoId, uint MonteurKilometerstand)
    {
        try
        {
            var command = new OnderhoudsopdrachtStarten
            {
                MonteurKilometerstand = MonteurKilometerstand,
            };
            var response = await _baseUrl
                .AppendPathSegment("Onderhoudsopdracht/Starten")
                .AppendPathSegment(autoId)
                .PostJsonAsync(command)
                .ReceiveJson<Response>();
            return response;
        }
        catch (FlurlHttpException e)
        {
            if (e.StatusCode == null)
            {
                logger.LogError("No Connection was able to be made to {Url}", e.Call.Request.Url);
                return new Response
                {
                    Success = false,
                    Message = "Geen verbinding met onderhoudsservice."
                };
            }

            logger.LogError(e, "Failed to starten onderhoudsopdracht at {Url}", e.Call.Request.Url);
            return new Response
            {
                Success = false,
                Message = "Er is een fout opgetreden bij het starten van de onderhoudsopdracht."
            };
        }
    }
    
    public async Task<Response> StartGegevensToevoegenAsync(Guid autoId, int MonteurKilometerstand)
    {
        try
        {
            var command = new OnderhoudsopdrachtStarten
            {
                MonteurKilometerstand = (uint) MonteurKilometerstand,
            };
            var response = await _baseUrl
                .AppendPathSegment("Onderhoudsopdracht/Startgegevens")
                .AppendPathSegment(autoId)
                .PostJsonAsync(command)
                .ReceiveJson<Response>();
            return response;
        }
        catch (FlurlHttpException e)
        {
            if (e.StatusCode == null)
            {
                logger.LogError("No Connection was able to be made to {Url}", e.Call.Request.Url);
                return new Response
                {
                    Success = false,
                    Message = "Geen verbinding met onderhoudsservice."
                };
            }

            logger.LogError(e, "Failed to starten onderhoudsopdracht at {Url}", e.Call.Request.Url);
            return new Response
            {
                Success = false,
                Message = "Er is een fout opgetreden bij het starten van de onderhoudsopdracht."
            };
        }
    }
    
    public async Task<IEnumerable<Werkzaamheid>> GetAllWerkzaamhedenAsync()
    {
        try
        {
            var response = await _baseUrl
                .AppendPathSegment("Werkzaamheden")
                .GetJsonAsync<IEnumerable<Werkzaamheid>>();

            return response;
        }
        catch (FlurlHttpException e)
        {
            if (e.StatusCode == null)
            {
                logger.LogError("No Connection was able to be made to {Url}", e.Call.Request.Url);
            }
            return [];
        }
    }

    public async Task<bool> VoegWerkzaamheidToeAanOnderhoudsopdrachtAsync(Guid werkzaamheidId, Guid autoId)
    {
        var command = new AddWerkzaamheidToOnderhoudsopdracht()
        {
            AutoId = autoId,
            WerkzaamheidId = werkzaamheidId
        };
        
        try
        {
            var response = await _baseUrl
                .AppendPathSegment("Onderhoudsopdracht/WerkzaamheidToevoegen")
                .PostJsonAsync(command);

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
    
    public async Task<bool> VoegUurtariefWerkzaamheidToeAanOnderhoudsopdrachtAsync(UurtariefWerkzaamheid args, Guid autoId)
    {
        var command = new AddUurtariefWerkzaamheidToOnderhoudsopdracht
        {
            AutoId = autoId,
            WerkzaamheidId = args.Werkzaamheid.Id,
            Minuten = args.Minuten,
            Uren = args.Uren,
            Beschrijving = args.beschrijving
        };
        
        try
        {
            var response = await _baseUrl
                .AppendPathSegment("Onderhoudsopdracht/UurtariefWerkzaamheidToevoegen")
                .PostJsonAsync(command);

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