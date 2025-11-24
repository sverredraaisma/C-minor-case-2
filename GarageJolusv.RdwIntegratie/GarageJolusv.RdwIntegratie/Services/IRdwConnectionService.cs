using System.Xml.Linq;

namespace GarageJolusv.RdwIntegratie.Services;

public interface IRdwConnectionService
{
    Task<XDocument> SendKeuringVerzoekAsync(XDocument keuringsVerzoek);
}