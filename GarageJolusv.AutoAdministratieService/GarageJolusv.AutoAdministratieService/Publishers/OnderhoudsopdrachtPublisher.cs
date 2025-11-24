using GarageJolusv.AutoAdministratieService.Models;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Events;
using Nijntje.EventRouting;

namespace GarageJolusv.AutoAdministratieService.Publishers;

public class OnderhoudsopdrachtPublisher(INijntjePublisher publisher) : IOnderhoudsopdrachtPublisher
{
    public async Task PublishOnderhoudsopdrachtSubmitted(Auto auto, Onderhoudsopdracht opdracht)
    {
        var eventBody = new OnderhoudsopdrachtSubmitted(Guid.NewGuid())
        {
            AutoId = auto.Id,
            Kenteken = auto.Kenteken,
            NaamEigenaar = auto.NaamEigenaar,
            Kilometerstand = opdracht.Kilometerstand
        };

        await publisher.PublishAsync("GarageJolusv.AutoAdministratieService.OnderhoudsopdrachtSubmitted", eventBody);
    }
}