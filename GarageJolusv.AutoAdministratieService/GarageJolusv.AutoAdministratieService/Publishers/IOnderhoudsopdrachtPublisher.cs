using GarageJolusv.AutoAdministratieService.Models;

namespace GarageJolusv.AutoAdministratieService.Publishers;

public interface IOnderhoudsopdrachtPublisher
{
    public Task PublishOnderhoudsopdrachtSubmitted(Auto auto, Onderhoudsopdracht opdracht);
}