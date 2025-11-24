using System.Net;
using System.Text;
using System.Xml.Linq;

namespace GarageJolusv.RdwIntegratie.Services;

public class RdwConnectionService(HttpClient httpClient, ILogger<RdwConnectionService> logger): IRdwConnectionService
{
    private static readonly string RdwUrl = "https://apkservicerdw.hu.minor.infosupport.dev/apk/Keuringsverzoek";
    
    public async Task<XDocument> SendKeuringVerzoekAsync(XDocument keuringsVerzoek)
    {
        if (keuringsVerzoek == null)
        {
            logger.LogError("keuringsVerzoek is invalid");
            throw new ArgumentNullException(nameof(keuringsVerzoek));
        }

        try
        {
            using var httpContent = new StringContent(keuringsVerzoek.ToString(SaveOptions.DisableFormatting), Encoding.UTF8, "application/xml");
            using HttpResponseMessage response = await httpClient.PostAsync(RdwUrl, httpContent).ConfigureAwait(false);

            response.EnsureSuccessStatusCode();
            
            string responseContent = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            
            var responseXml = XDocument.Parse(responseContent);

            return responseXml;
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

