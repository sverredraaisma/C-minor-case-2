using GarageJolusv.CommunicationModels.AutoAdministratieService.Commands.Onderhoudsopdracht;

namespace GarageJolusv.AutoAdministratieService.Services;

public interface IOnderhoudsopdrachtService
{
    public Task<string> HandleNewOnderhoudsopdrachtRequest(CreateOnderhoudsopdracht command);
}