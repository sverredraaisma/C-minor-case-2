using GarageJolusv.CommunicationModels.AutoAdministratieService.Commands.Onderhoudsopdracht;
using GarageJolusv.Portaal.Models.Administratie;

namespace GarageJolusv.Portaal.Agents;

public interface IAutoAdministratieAgent
{
    public Task<CreateOnderhoudsopdrachtResponse> CreateOnderhoudsopdracht(Onderhoudsopdracht opdracht);
    public Task<IEnumerable<Auto>> GetAllAutosOpTerrein();
}