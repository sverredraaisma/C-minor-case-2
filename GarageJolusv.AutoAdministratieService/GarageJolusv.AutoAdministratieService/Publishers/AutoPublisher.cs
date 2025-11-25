using GarageJolusv.AutoAdministratieService.Models;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Events;
using Nijntje.EventRouting;
using ApiStatus = GarageJolusv.CommunicationModels.AutoAdministratieService.Models.AutoStatus;

namespace GarageJolusv.AutoAdministratieService.Publishers;

public class AutoPublisher(INijntjePublisher publisher) : IAutoPublisher
{
    public async Task PublishStatusChanged(Guid autoId, AutoStatus status, Guid correlationId = default)
    {
        await publisher.PublishAsync(
            GetTopic(status), 
            new AutoStatusChanged(correlationId)
            {
                AutoId = autoId,
                Status = GetApiStatus(status)
            });
    }
    
    private static string GetTopic(AutoStatus status) => $"GarageJolusv.AutoAdministratieService.AutoStatusChanged.{status}";

    private static ApiStatus GetApiStatus(AutoStatus status) => status switch
        {
            AutoStatus.InSysteem => ApiStatus.InSysteem,
            AutoStatus.Aangemeld => ApiStatus.Aangemeld,
            AutoStatus.InOnderhoudGenomen => ApiStatus.InOnderhoudGenomen,
            AutoStatus.KlaarGemeld => ApiStatus.KlaarGemeld,
            AutoStatus.InSteekProef => ApiStatus.InSteekProef,
            AutoStatus.Afgemeld => ApiStatus.Afgemeld,
            AutoStatus.BestuurderGebeld => ApiStatus.BestuurderGebeld,
            AutoStatus.Opgehaald => ApiStatus.Opgehaald,
            _ => throw new ArgumentOutOfRangeException(nameof(status), status, null)
        };
}