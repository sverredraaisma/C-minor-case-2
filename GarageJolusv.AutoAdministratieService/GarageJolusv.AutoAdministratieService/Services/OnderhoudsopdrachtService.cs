using GarageJolusv.AutoAdministratieService.Models;
using GarageJolusv.AutoAdministratieService.Publishers;
using GarageJolusv.AutoAdministratieService.Repositories;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Commands.Onderhoudsopdracht;

namespace GarageJolusv.AutoAdministratieService.Services;

public class OnderhoudsopdrachtService(
    IAutoRepository autoRepository,
    ILeaseBedrijfRepository leaseBedrijfRepository,
    IOnderhoudsopdrachtPublisher publisher,
    IAutoPublisher autoPublisher
) : IOnderhoudsopdrachtService
{
    public async Task<string> HandleNewOnderhoudsopdrachtRequest(CreateOnderhoudsopdracht command)
    {
        string message;
        var leaseBedrijf = command.LeaseBedrijfId != null ? 
            leaseBedrijfRepository.GetLeaseBedrijfById(command.LeaseBedrijfId.Value)
            : null;
        
        var auto = autoRepository.GetAutoByKenteken(command.Kenteken);
        if (auto == null || 
            !auto.NaamBestuurder.Equals(command.NaamEigenaar, StringComparison.InvariantCultureIgnoreCase) || 
            !auto.Telefoonnummer.Equals(command.Telefoonnummer, StringComparison.InvariantCultureIgnoreCase) || 
            !auto.Adres.Equals(command.Adres, StringComparison.InvariantCultureIgnoreCase) ||
            auto.LeaseBedrijf != leaseBedrijf)
        {
            auto = new Auto
            {
                NaamBestuurder = command.NaamEigenaar,
                Kenteken = command.Kenteken,
                Telefoonnummer = command.Telefoonnummer,
                Adres = command.Adres,
                LeaseBedrijf = leaseBedrijf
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