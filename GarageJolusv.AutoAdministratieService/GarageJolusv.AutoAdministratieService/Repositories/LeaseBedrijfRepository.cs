using GarageJolusv.AutoAdministratieService.EFMappings;
using GarageJolusv.AutoAdministratieService.Models;

namespace GarageJolusv.AutoAdministratieService.Repositories;

public class LeaseBedrijfRepository(AutoAdministratieContext context) : ILeaseBedrijfRepository
{
    public IEnumerable<LeaseBedrijf> GetAllLeaseBedrijven()
    {
        return context.LeaseBedrijven.ToList();
    }

    public LeaseBedrijf? GetLeaseBedrijfById(Guid id)
    {
        return context.LeaseBedrijven.FirstOrDefault(lb => lb.Id == id);
    }
}