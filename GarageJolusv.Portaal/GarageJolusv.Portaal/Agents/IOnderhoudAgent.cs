using GarageJolusv.CommunicationModels.OnderhoudService.Commands;
using GarageJolusv.CommunicationModels.OnderhoudService.Models;
using GarageJolusv.Portaal.Models.Onderhoud;

namespace GarageJolusv.Portaal.Agents;

public interface IOnderhoudAgent
{
    Task<IEnumerable<Onderhoudsopdracht>> GetAllOnderhoudsopdrachtenAsync();
    Task<Response> AfrondenOnderhoudsopdrachtAsync(Guid opdrachtId);
    Task<Response> StartenOnderhoudsopdrachtAsync(Guid opdrachtId, uint kilometerstand);
}
