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

    public async Task PublishOnderhoudsopdrachtAfgerond(Onderhoudsopdracht onderhoudsopdracht)
    {
        var onderhoudsopdrachtAfgerond = new OnderhoudsopdrachtAfgerond(Guid.NewGuid())
        {
            AutoId = onderhoudsopdracht.AutoId,
            Kenteken = onderhoudsopdracht.Kenteken,
            NaamEigenaar = onderhoudsopdracht.NaamEigenaar,
            Kilometerstand = onderhoudsopdracht.MonteurKilometerstand,
            Keuringsdatum = DateTime.UtcNow
        };

        if (onderhoudsopdracht.IsApkKeuring)
        {
            await _publisher.PublishAsync(
                "GarageJolusv.OnderhoudService.OnderhoudsopdrachtAfgerond.Apk",
                onderhoudsopdrachtAfgerond);
        }
        else
        {
            await _publisher.PublishAsync(
                "GarageJolusv.OnderhoudService.OnderhoudsopdrachtAfgerond.Standaard",
                onderhoudsopdrachtAfgerond);
        }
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
