using GarageJolusv.OnderhoudService.Models;

namespace GarageJolusv.OnderhoudService.Services;

public interface IWerkzaamheidService
{
    IEnumerable<Werkzaamheid> GetAllWerkzaamheden();
}