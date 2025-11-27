using GarageJolusv.AutoAdministratieService.Models;
using GarageJolusv.AutoAdministratieService.Publishers;
using GarageJolusv.AutoAdministratieService.Repositories;
using GarageJolusv.CommunicationModels.OnderhoudService.Events;
using GarageJolusv.CommunicationModels.RdwIntegratie.Events;
using Nijntje.Builder;

namespace GarageJolusv.AutoAdministratieService.EventListeners;

[EventListener]
public class AutoStatusListener(
    IAutoRepository repository,
    IAutoPublisher publisher )
{
    [Handler("GarageJolusv.OnderhoudService.OnderhoudsopdrachtGestart")]
    public async Task HandleOnderhoudsopdrachtGestart(OnderhoudsopdrachtGestart @event)
    {
        repository.UpdateAutoStatus(@event.autoId, AutoStatus.InOnderhoudGenomen);
        await publisher.PublishStatusChanged(@event.autoId, AutoStatus.InOnderhoudGenomen, @event.CorrelationId);
    }
    
    [Handler("GarageJolusv.OnderhoudService.OnderhoudsopdrachtAfgerond.Apk")]
    public async Task HandleOnderhoudAfgerondApk(OnderhoudsopdrachtAfgerond @event)
    {
        repository.UpdateAutoStatus(@event.AutoId, AutoStatus.KlaarGemeld);
        await publisher.PublishStatusChanged(@event.AutoId, AutoStatus.KlaarGemeld, @event.CorrelationId);
    }

    [Handler("GarageJolusv.OnderhoudService.OnderhoudsopdrachtAfgerond.Standaard")]
    public async Task HandleOnderhoudAfgerondStandaard(OnderhoudsopdrachtAfgerond @event)
    {
        repository.UpdateAutoStatus(@event.AutoId, AutoStatus.Afgemeld);
        await publisher.PublishStatusChanged(@event.AutoId, AutoStatus.Afgemeld, @event.CorrelationId);
    }

    [Handler("GarageJolusv.RdwIntegratie.KeuringRegistratieAfgerond")]
    public async Task HandleKeuringRegistratieAfgerond(KeuringRegistratieAfgerond @event)
    {
        if (@event.HasSteekproef)
        {
            repository.UpdateAutoStatus(@event.AutoId, AutoStatus.InSteekProef);
            await publisher.PublishStatusChanged(@event.AutoId, AutoStatus.InSteekProef, @event.CorrelationId);
        }
        else
        {
            repository.UpdateAutoStatus(@event.AutoId, AutoStatus.Afgemeld);
            await publisher.PublishStatusChanged(@event.AutoId, AutoStatus.Afgemeld, @event.CorrelationId);
        }
    }
}