using GarageJolusv.CommunicationModels.OnderhoudService.Commands;
using GarageJolusv.CommunicationModels.OnderhoudService.Models;
using GarageJolusv.Portaal.Models.Onderhoud;

namespace GarageJolusv.Portaal.Agents;

public interface IOnderhoudAgent
{
    Task<IEnumerable<Onderhoudsopdracht>> GetAllOnderhoudsopdrachtenAsync();
    Task<Onderhoudsopdracht> GetOnderhoudsopdrachtAsync(Guid id);
    Task<IEnumerable<Werkzaamheid>> GetAllWerkzaamhedenAsync();
    Task<bool> VoegWerkzaamheidToeAanOnderhoudsopdrachtAsync(Guid werkzaamheidId, Guid onderhoudsopdrachtId);
    Task<bool> VoegUurtariefWerkzaamheidToeAanOnderhoudsopdrachtAsync(UurtariefWerkzaamheid args, Guid autoId);
    Task<Response> AfrondenOnderhoudsopdrachtAsync(Guid opdrachtId);
    Task<Response> StartenOnderhoudsopdrachtAsync(Guid opdrachtId, uint kilometerstand);
    Task<Response> StartGegevensToevoegenAsync(Guid autoId, int MonteurKilometerstand);
    Task<IEnumerable<Onderhoudsopdracht>> GetAllAfgerondeOnderhoudsopdrachtenAsync();
}
