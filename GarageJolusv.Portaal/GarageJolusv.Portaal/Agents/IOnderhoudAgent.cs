using GarageJolusv.Portaal.Models.Onderhoud;

namespace GarageJolusv.Portaal.Agents;

public interface IOnderhoudAgent
{
    Task<IEnumerable<Onderhoudsopdracht>> GetAllOnderhoudsopdrachtenAsync();
    Task<bool> AfrondenOnderhoudsopdrachtAsync(Guid opdrachtId);
}
