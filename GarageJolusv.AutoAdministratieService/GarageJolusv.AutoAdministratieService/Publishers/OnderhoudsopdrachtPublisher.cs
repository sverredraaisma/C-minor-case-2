using GarageJolusv.AutoAdministratieService.Models;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Events;
using Nijntje.EventRouting;

namespace GarageJolusv.AutoAdministratieService.Publishers;

public class OnderhoudsopdrachtPublisher(INijntjePublisher publisher) : IOnderhoudsopdrachtPublisher
{
    public async Task PublishOnderhoudsopdrachtSubmitted(Auto auto, Onderhoudsopdracht opdracht)
    {
        var eventBody = new OnderhoudsopdrachtSubmitted(Guid.NewGuid())
        {
            AutoId = auto.Id,
            Kenteken = auto.Kenteken,
            NaamEigenaar = auto.LeaseBedrijf?.Naam ?? auto.NaamBestuurder,
            Telefoonnummer = auto.LeaseBedrijf?.Telefoonnummer ?? auto.Telefoonnummer,
            Kilometerstand = opdracht.Kilometerstand,
            IsApkKeuring = opdracht.IsApkKeuring,
            Merk = opdracht.Merk,
            Onderhoudsomschrijving = opdracht.Onderhoudsomschrijving,
            Type = opdracht.Type,
            MotorType = opdracht.MotorType
        };

        await publisher.PublishAsync("GarageJolusv.AutoAdministratieService.OnderhoudsopdrachtSubmitted", eventBody);
    }
}