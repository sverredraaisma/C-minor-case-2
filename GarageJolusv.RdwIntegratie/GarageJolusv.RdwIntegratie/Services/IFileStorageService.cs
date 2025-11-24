using System.Xml.Linq;
using GarageJolusv.CommunicationModels.OnderhoudService.Events;

namespace GarageJolusv.RdwIntegratie.Services;

public interface IFileStorageService
{
    Guid SaveRegistrationFile(XDocument document, OnderhoudsopdrachtAfgerond eventArg);
    void SaveAanvraagReactieFile(XDocument document, OnderhoudsopdrachtAfgerond eventArg, Guid registrationId, bool resultaat);
}