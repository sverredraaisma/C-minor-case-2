using GarageJolusv.AutoAdministratieService.EFMappings;
using GarageJolusv.AutoAdministratieService.Models;
using Microsoft.EntityFrameworkCore;

namespace GarageJolusv.AutoAdministratieService.Repositories;

public class AutoRepository(AutoAdministratieContext context) : IAutoRepository
{
    public IEnumerable<Auto> GetAutosOpTerrein()
    {
        return context.Autos
            .Include(a => a.LeaseBedrijf)
            .Where(a => a.Status != AutoStatus.InSysteem);
    }

    public Auto? GetAuto(Guid id)
    {
        return context.Autos
            .Include(a => a.LeaseBedrijf)
            .FirstOrDefault(a => a.Id == id);
    }

    public Auto? GetAutoByKenteken(string kenteken)
    {
        return context.Autos
            .Include(a => a.LeaseBedrijf)
            .FirstOrDefault(a => a.Kenteken == kenteken);
    }

    public void AddAuto(Auto auto)
    {
        context.Autos.Add(auto);
        context.SaveChanges();
    }

    public void UpdateAutoStatus(Guid id, AutoStatus status)
    {
        var auto = GetAuto(id);
        if (auto == null) return;
        auto.Status = status;
        context.SaveChanges();
    }
}