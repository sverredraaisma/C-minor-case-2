using GarageJolusv.AutoAdministratieService.Models;

namespace GarageJolusv.AutoAdministratieService.Publishers;

public interface IAutoPublisher
{
    public Task PublishStatusChanged(Guid autoId, AutoStatus status, Guid correlationId = default);
}