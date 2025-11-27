using GarageJolusv.OnderhoudService.Models;
using GarageJolusv.OnderhoudService.Repositories;

namespace GarageJolusv.OnderhoudService.Services;

public class WerkzaamheidService(IOnderhoudRepository repository): IWerkzaamheidService
{
    public IEnumerable<Werkzaamheid> GetAllWerkzaamheden()
    {
        return repository.GetAllWerkzaamheden();
    }
}