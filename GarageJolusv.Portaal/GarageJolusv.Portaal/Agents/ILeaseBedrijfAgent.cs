using GarageJolusv.CommunicationModels.AutoAdministratieService.Models;

namespace GarageJolusv.Portaal.Agents;

public interface ILeaseBedrijfAgent
{
    public Task<IEnumerable<LeaseBedrijf>> GetAllLeaseBedrijvenAsync();
}