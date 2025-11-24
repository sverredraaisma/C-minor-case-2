using System.Xml.Linq;
using GarageJolusv.CommunicationModels.OnderhoudService.Events;

namespace GarageJolusv.RdwIntegratie.Services;

public interface IXmlParsingService
{
    XDocument BuildXmlKeuringVerzoek(OnderhoudsopdrachtAfgerond eventArg);
    bool IsSelectedForSteekproef(XDocument xml);
}