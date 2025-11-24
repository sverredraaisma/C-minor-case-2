using GarageJolusv.AutoAdministratieService.Models;

namespace GarageJolusv.AutoAdministratieService.Repositories;

public interface IAutoRepository
{
    IEnumerable<Auto> GetAutosOpTerrein();
    Auto? GetAuto(Guid id);
    Auto? GetAutoByKenteken(string kenteken);
    void AddAuto(Auto auto);
    void UpdateAutoStatus(Guid id, AutoStatus status);
}