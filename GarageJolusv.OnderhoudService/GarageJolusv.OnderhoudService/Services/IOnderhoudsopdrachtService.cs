using GarageJolusv.OnderhoudService.Models;

namespace GarageJolusv.OnderhoudService.Services;

public interface IOnderhoudsopdrachtService
{
    void CreateOnderhoudsopdracht(Onderhoudsopdracht onderhoudsopdracht);
    IEnumerable<Onderhoudsopdracht> GetAllOnderhoudsopdrachten();
    Task OnderhoudsOpdrachtAfronden(Guid autoId);
}
