using GarageJolusv.CommunicationModels.OnderhoudService.Commands;
using GarageJolusv.CommunicationModels.OnderhoudService.Models;
using GarageJolusv.OnderhoudService.Models;

namespace GarageJolusv.OnderhoudService.Services;

public interface IOnderhoudsopdrachtService
{
    void CreateOnderhoudsopdracht(Onderhoudsopdracht onderhoudsopdracht);
    IEnumerable<Onderhoudsopdracht> GetAllOnderhoudsopdrachten();
    Task<Response> OnderhoudsOpdrachtAfronden(Guid autoId);
    Task<Response> OnderhoudsOpdrachtStarten(Guid autoId, OnderhoudsopdrachtStarten onderhoudsopdracht);
}
