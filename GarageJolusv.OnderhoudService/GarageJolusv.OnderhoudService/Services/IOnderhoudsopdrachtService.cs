using GarageJolusv.CommunicationModels.OnderhoudService.Commands;
using GarageJolusv.CommunicationModels.OnderhoudService.Commands;
using GarageJolusv.CommunicationModels.OnderhoudService.Models;
using GarageJolusv.OnderhoudService.Models;

namespace GarageJolusv.OnderhoudService.Services;

public interface IOnderhoudsopdrachtService
{
    void CreateOnderhoudsopdracht(Onderhoudsopdracht onderhoudsopdracht);
    IEnumerable<Onderhoudsopdracht> GetAllOnderhoudsopdrachten();
    IEnumerable<Onderhoudsopdracht> GetAllAfgerondeOnderhoudsopdrachten();
    Onderhoudsopdracht GetById(Guid id);
    void AddWerkzaamheidToOnderhoudsOpdracht(Guid autoId, Guid werkzaamheidId);
    void AddUurtariefWerkzaamheidToOnderhoudsOpdracht(AddUurtariefWerkzaamheidToOnderhoudsopdracht werkzaamheid);
    Task<Response> OnderhoudsOpdrachtAfronden(Guid autoId);
    Task<Response> OnderhoudsOpdrachtStarten(Guid autoId, OnderhoudsopdrachtStarten onderhoudsopdracht);
    Task<Response> StartGegevensToevoegen(Guid autoId, OnderhoudsopdrachtStarten opdrachtStarten);
}
