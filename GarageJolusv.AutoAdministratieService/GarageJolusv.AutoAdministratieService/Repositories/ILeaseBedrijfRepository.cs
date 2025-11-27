using GarageJolusv.AutoAdministratieService.Models;

namespace GarageJolusv.AutoAdministratieService.Repositories;

public interface ILeaseBedrijfRepository
{
    IEnumerable<LeaseBedrijf> GetAllLeaseBedrijven();
    LeaseBedrijf? GetLeaseBedrijfById(Guid id);
}