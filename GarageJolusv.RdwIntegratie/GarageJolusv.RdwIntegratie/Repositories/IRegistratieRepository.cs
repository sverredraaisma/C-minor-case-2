using GarageJolusv.CommunicationModels.OnderhoudService.Events;
using GarageJolusv.RdwIntegratie.EFMappings;
using GarageJolusv.RdwIntegratie.Models;

namespace GarageJolusv.RdwIntegratie.Repositories;

public interface IRegistratieRepository
{
    Auto GetAuto(OnderhoudsopdrachtAfgerond eventArg);
    RegistratieVerzoek GetVerzoek(Guid id);
    void SaveRegistratieVerzoek(RegistratieVerzoek registratieVerzoek);
    void SaveRegistratieReactie(RegistratieReactie registratieReactie);
}