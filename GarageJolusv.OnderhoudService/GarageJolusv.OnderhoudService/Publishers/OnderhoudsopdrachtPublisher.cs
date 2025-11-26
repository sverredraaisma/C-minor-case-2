using GarageJolusv.CommunicationModels.OnderhoudService.Events;
using GarageJolusv.OnderhoudService.Models;
using Nijntje.EventRouting;

namespace GarageJolusv.OnderhoudService.Publishers;

public class OnderhoudsopdrachtPublisher : IOnderhoudsopdrachtPublisher
{
    private readonly INijntjePublisher _publisher;

    public OnderhoudsopdrachtPublisher(INijntjePublisher publisher)
    {
        _publisher = publisher;
    }

    public async Task PublishOnderhoudsopdrachtAfgerond(Onderhoudsopdracht onderhoudsopdrachtd)
    {
        var onderhoudsopdrachtAfgerond = new OnderhoudsopdrachtAfgerond(Guid.NewGuid())
        {
            AutoId = onderhoudsopdrachtd.AutoId,
            Kenteken = onderhoudsopdrachtd.Kenteken,
            NaamEigenaar = onderhoudsopdrachtd.NaamEigenaar,
            Kilometerstand = onderhoudsopdrachtd.Kilometerstand,
            Keuringsdatum = DateTime.UtcNow
        };

        await _publisher.PublishAsync("GarageJolusv.OnderhoudService.OnderhoudsopdrachtAfgerond.Apk", onderhoudsopdrachtAfgerond);
    }

    public async Task PublishOnderhoudsopdrachtGestart(Guid autoId)
    {
        var onderhoudsopdrachtGestart = new OnderhoudsopdrachtGestart(Guid.NewGuid())
        {
            autoId = autoId
        };

        await _publisher.PublishAsync("GarageJolusv.OnderhoudService.OnderhoudsopdrachtGestart", onderhoudsopdrachtGestart);
    }
}
