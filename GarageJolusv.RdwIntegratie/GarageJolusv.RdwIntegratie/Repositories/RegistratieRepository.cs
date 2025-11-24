using GarageJolusv.CommunicationModels.OnderhoudService.Events;
using GarageJolusv.RdwIntegratie.EFMappings;
using GarageJolusv.RdwIntegratie.Models;

namespace GarageJolusv.RdwIntegratie.Repositories;

public class RegistratieRepository(RdwRegistratieContext context): IRegistratieRepository
{
    public Auto GetAuto(OnderhoudsopdrachtAfgerond eventArgs)
    {
        Auto? auto = context.Autos.FirstOrDefault(auto => auto.Id == eventArgs.AutoId);

        if (auto != null) return auto;
        
        auto = new Auto
        {
            Id = eventArgs.AutoId,
            NaamEigenaar = eventArgs.NaamEigenaar,
            Kenteken = eventArgs.Kenteken
        };
            
        context.Autos.Add(auto);
        context.SaveChanges();
        
        return auto;
    }

    public RegistratieVerzoek GetVerzoek(Guid id)
    {
        return context.RegistratieVerzoeken.First(registratie => registratie.Id == id);
    }

    public void SaveRegistratieVerzoek(RegistratieVerzoek registratieVerzoek)
    {
        context.RegistratieVerzoeken.Add(registratieVerzoek);
        context.SaveChanges();
    }

    public void SaveRegistratieReactie(RegistratieReactie registratieReactie)
    {
        context.RegistratieReacties.Add(registratieReactie);
        context.SaveChanges();
    }
}