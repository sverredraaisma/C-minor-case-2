using GarageJolusv.CommunicationModels.AutoAdministratieService.Events;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Models;
using GarageJolusv.OnderhoudService.Models;
using GarageJolusv.OnderhoudService.Services;
using Nijntje.Builder;

namespace GarageJolusv.OnderhoudService.Listeners;

[EventListener]
public class OnderhoudspdrachtEventListener
{
    private readonly IOnderhoudsopdrachtService _onderhoudsopdrachtService;
    private readonly ILogger<OnderhoudspdrachtEventListener> _logger;

    public OnderhoudspdrachtEventListener(IOnderhoudsopdrachtService onderhoudsopdrachtService, ILogger<OnderhoudspdrachtEventListener> logger)
    {
        _onderhoudsopdrachtService = onderhoudsopdrachtService;
        _logger = logger;
    }

    [Handler(topic: "GarageJolusv.AutoAdministratieService.OnderhoudsopdrachtSubmitted")]
    public void OnderhoudOpdrachtSubmitted(OnderhoudsopdrachtSubmitted onderhoudsopdrachtSubmitted)
    {
        _logger.LogInformation("Received OnderhoudsopdrachtSubmitted event for AutoId: {AutoId}", onderhoudsopdrachtSubmitted.AutoId);
        var onderhoudsopdracht = new Onderhoudsopdracht
        {
            AutoId = onderhoudsopdrachtSubmitted.AutoId,
            Kenteken = onderhoudsopdrachtSubmitted.Kenteken,
            NaamEigenaar = onderhoudsopdrachtSubmitted.NaamEigenaar,
            Kilometerstand = onderhoudsopdrachtSubmitted.Kilometerstand,
            Telefoonnummer = onderhoudsopdrachtSubmitted.Telefoonnummer,
            Merk = onderhoudsopdrachtSubmitted.Merk,
            Type = onderhoudsopdrachtSubmitted.Type,
            MotorType = onderhoudsopdrachtSubmitted.MotorType.ToString(),
            Onderhoudsomschrijving = onderhoudsopdrachtSubmitted.Onderhoudsomschrijving,
            IsApkKeuring = onderhoudsopdrachtSubmitted.IsApkKeuring,
            InsertedAt = DateTime.Now.ToUniversalTime(),
        };

        _onderhoudsopdrachtService.CreateOnderhoudsopdracht(onderhoudsopdracht);
    }
}
