using GarageJolusv.CommunicationModels.RdwIntegratie.Events;
using Nijntje.EventRouting;

namespace GarageJolusv.RdwIntegratie.Publishers;

public class KeuringResultaatPublisher(INijntjePublisher publisher): IKeuringResultaatPublisher
{
    public async Task PublishKeuringVerzoekResultaat(Guid corralationId, Guid autoId, bool isSelectedForSteekproef)
    {
        var registratieEvent = new KeuringRegistratieAfgerond(corralationId)
        {
            AutoId = autoId,
            HasSteekproef = isSelectedForSteekproef
        };
        
        await publisher.PublishAsync("GarageJolusv.RdwIntegratie.KeuringRegistratieAfgerond",  registratieEvent);
    }
}