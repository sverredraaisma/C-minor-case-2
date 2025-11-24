using GarageJolusv.CommunicationModels.OnderhoudService.Events;
using GarageJolusv.RdwIntegratie.Publishers;
using GarageJolusv.RdwIntegratie.Services;
using Nijntje.Builder;

namespace GarageJolusv.RdwIntegratie.EventListeners;

[EventListener]
public class OnderhoudAfgerondEventListener(
    IXmlParsingService xmlParsingService,
    IRdwConnectionService connectionService, 
    IKeuringResultaatPublisher keuringResultaatPublisher,
    ILogger<OnderhoudAfgerondEventListener> logger): IOnderhoudAfgerondEventListener
{

    [Handler("GarageJolusv.OnderhoudService.OnderhoudOpdrachtAfgerond.Apk")]
    public async Task ApkKeuringHandler(OnderhoudsopdrachtAfgerond eventArg)
    {
        try
        {
            var keuringVerzoek = xmlParsingService.BuildXmlKeuringVerzoek(eventArg);
            var aanvraagResponse = await connectionService.SendKeuringVerzoekAsync(keuringVerzoek);
            var isSelectedForSteekproef = xmlParsingService.IsSelectedForSteekproef(aanvraagResponse);
            keuringResultaatPublisher.PublishKeuringVerzoekResultaat(
                eventArg.CorrelationId, 
                eventArg.AutoId, 
                isSelectedForSteekproef).Wait();
        }
        catch (HttpRequestException httpEx)
        {
            logger.LogError(httpEx, "HTTP request failed: {message}", httpEx.Message);
            throw;
        }
        catch (System.Xml.XmlException xmlEx)
        {
            logger.LogError(xmlEx, "Response is not valid XML: {message}", xmlEx.Message);
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error sending keuringsverzoek: {message}", ex.Message);
            throw;
        }
    }
}