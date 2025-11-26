using GarageJolusv.OnderhoudService.Models;

namespace GarageJolusv.OnderhoudService.Publishers;

public interface IOnderhoudsopdrachtPublisher
{
    Task PublishOnderhoudsopdrachtAfgerond(Onderhoudsopdracht onderhoudsopdrachtd);
    Task PublishOnderhoudsopdrachtGestart(Guid autoId);
}
