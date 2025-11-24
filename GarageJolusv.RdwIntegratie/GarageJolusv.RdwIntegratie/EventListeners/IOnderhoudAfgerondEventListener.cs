using GarageJolusv.CommunicationModels.OnderhoudService.Events;

namespace GarageJolusv.RdwIntegratie.EventListeners;

public interface IOnderhoudAfgerondEventListener
{
    public Task ApkKeuringHandler(OnderhoudsopdrachtAfgerond eventArgs);
}