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
    IFileStorageService fileStorageService,
    ILogger<OnderhoudAfgerondEventListener> logger): IOnderhoudAfgerondEventListener
{

    [Handler("GarageJolusv.OnderhoudService.OnderhoudsopdrachtAfgerond.Apk")]
    public async Task ApkKeuringHandler(OnderhoudsopdrachtAfgerond eventArgs)
    {
        try
        {
            var keuringVerzoek = xmlParsingService.BuildXmlKeuringVerzoek(eventArgs);
            var registrationId = fileStorageService.SaveRegistrationFile(keuringVerzoek, eventArgs);
            
            var aanvraagReactie = await connectionService.SendKeuringVerzoekAsync(keuringVerzoek);
            var isSelectedForSteekproef = xmlParsingService.IsSelectedForSteekproef(aanvraagReactie);
            
            fileStorageService.SaveAanvraagReactieFile(aanvraagReactie, eventArgs, registrationId, isSelectedForSteekproef);
            
            keuringResultaatPublisher.PublishKeuringVerzoekResultaat(
                eventArgs.CorrelationId, 
                eventArgs.AutoId, 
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