using GarageJolusv.CommunicationModels.AutoAdministratieService.Commands.Onderhoudsopdracht;
using GarageJolusv.Portaal.Models.Administratie;
using Auto = GarageJolusv.CommunicationModels.AutoAdministratieService.Models.Auto;

namespace GarageJolusv.Portaal.Agents;

public interface IAutoAdministratieAgent
{
    public Task<CreateOnderhoudsopdrachtResponse> CreateOnderhoudsopdrachtAsync(Onderhoudsopdracht opdracht);
    public Task<IEnumerable<Auto>> GetAllAutosOpTerreinAsync();
    public Task<bool> SetAutoBestuurderGebeldAsync(Guid id);
    public Task<bool> SetAutoOpgehaaldAsync(Guid id);
    public Task<bool> SetSteekproefUitgevoerdAsync(Guid id);
}