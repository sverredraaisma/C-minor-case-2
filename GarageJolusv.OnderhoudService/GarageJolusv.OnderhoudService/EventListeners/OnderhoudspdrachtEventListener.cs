using GarageJolusv.CommunicationModels.AutoAdministratieService.Events;
using GarageJolusv.OnderhoudService.Models;
using Nijntje.Builder;

namespace GarageJolusv.OnderhoudService.EventListeners;

[EventListener]
public class OnderhoudspdrachtEventListener
{
    [Handler(topic: "GarageJolusv.AutoAdministratieService.OnderhoudOpdrachtSubmitted")]
    public void OnderhoudOpdrachtSubmitted(OnderhoudsopdrachtSubmitted onderhoudsopdrachtSubmitted)
    {
        var onderhoudsopdracht = new Onderhoudsopdracht
        {
            AutoId = onderhoudsopdrachtSubmitted.AutoId,
            Kenteken = onderhoudsopdrachtSubmitted.Kenteken,
            EigenaarNaam = onderhoudsopdrachtSubmitted.EigenaarNaam,
            Kilometerteller = onderhoudsopdrachtSubmitted.Kilometerteller
        };

        // Opslaan in database via service?
    }
}
