using GarageJolusv.AutoAdministratieService.Models;
using GarageJolusv.AutoAdministratieService.Publishers;
using GarageJolusv.AutoAdministratieService.Repositories;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Commands.Onderhoudsopdracht;

namespace GarageJolusv.AutoAdministratieService.Services;

public class OnderhoudsopdrachtService(
    IAutoRepository autoRepository,
    IOnderhoudsopdrachtPublisher publisher,
    IAutoPublisher autoPublisher
) : IOnderhoudsopdrachtService
{
    public async Task<string> HandleNewOnderhoudsopdrachtRequest(CreateOnderhoudsopdracht command)
    {
        string message;
        var auto = autoRepository.GetAutoByKenteken(command.Kenteken);
        if (auto == null || auto.NaamEigenaar != command.NaamEigenaar || auto.Telefoonnummer != command.Telefoonnummer)
        {
            auto = new Auto
            {
                NaamEigenaar = command.NaamEigenaar,
                Kenteken = command.Kenteken,
                Telefoonnummer = command.Telefoonnummer
            };
            autoRepository.AddAuto(auto);
            
            message = "Onderhoudsopdracht voor nieuwe auto aangemaakt.";
        } else message = "Onderhoudsopdracht voor bekende auto aangemaakt.";
        
        autoRepository.UpdateAutoStatus(auto.Id, AutoStatus.Aangemeld);
        await autoPublisher.PublishStatusChanged(auto.Id, AutoStatus.Aangemeld);
        await publisher.PublishOnderhoudsopdrachtSubmitted(
            auto,
            new Onderhoudsopdracht
            {
                Kilometerstand = command.Kilometerstand,
                IsApkKeuring = command.IsApkKeuring,
                Merk = command.Merk,
                Onderhoudsomschrijving = command.Onderhoudsomschrijving,
                Type = command.Type,
                MotorType = command.MotorType
            }
        );
        
        return message;
    }
}