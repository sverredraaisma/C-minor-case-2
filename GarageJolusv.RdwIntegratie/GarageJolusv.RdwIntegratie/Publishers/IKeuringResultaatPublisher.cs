using System.Xml.Linq;

namespace GarageJolusv.RdwIntegratie.Publishers;

public interface IKeuringResultaatPublisher
{
    Task PublishKeuringVerzoekResultaat(Guid corralationId, Guid autoId, bool isSelectedForSteekproef);
}