using GarageJolusv.CommunicationModels.OnderhoudService.Commands;
using GarageJolusv.OnderhoudService.Models;

namespace GarageJolusv.OnderhoudService.Repositories;

public interface IOnderhoudRepository
{
    void Create(Onderhoudsopdracht onderhoudsopdracht);
    IEnumerable<Onderhoudsopdracht> GetAll();
    IEnumerable<Onderhoudsopdracht> GetAllAfgerondOnderhoudsopdrachten();
    IEnumerable<Werkzaamheid> GetAllWerkzaamheden();
    void AddWerkzaamheidToOnderhoudsOpdracht(Guid autoId, Guid werkzaamheidId);
    void AddUurtariefWerkzaamheidToOnderhoudsOpdracht(AddUurtariefWerkzaamheidToOnderhoudsopdracht werkzaamheid);
    Onderhoudsopdracht? GetByAutoId(Guid autoId);
    Task UpdateStatusAsync(Guid autoId, OnderhoudsopdrachtStatus nieuweStatus);
    Task UpdateAsync(Onderhoudsopdracht onderhoudsopdracht);
}
