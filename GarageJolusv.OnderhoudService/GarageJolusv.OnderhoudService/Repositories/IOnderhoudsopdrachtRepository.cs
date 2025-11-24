using GarageJolusv.OnderhoudService.Models;

namespace GarageJolusv.OnderhoudService.Repositories;

public interface IOnderhoudsopdrachtRepository
{
    void Create(Onderhoudsopdracht onderhoudsopdracht);
    IEnumerable<Onderhoudsopdracht> GetAll();
    Onderhoudsopdracht GetByAutoId(Guid autoId);
}
