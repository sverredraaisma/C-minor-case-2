using GarageJolusv.OnderhoudService.Models;

namespace GarageJolusv.OnderhoudService.Publishers;

public interface IOnderhoudsopdrachtPublisher
{
    Task PublishOnderhoudsopdrachtAfgerond(Onderhoudsopdracht onderhoudsopdracht);
    Task PublishOnderhoudsopdrachtGestart(Guid autoId);
}
