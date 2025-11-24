using System.Xml;
using System.Xml.Linq;
using GarageJolusv.CommunicationModels.OnderhoudService.Events;
using GarageJolusv.RdwIntegratie.EventListeners;
using GarageJolusv.RdwIntegratie.Publishers;
using GarageJolusv.RdwIntegratie.Services;
using Microsoft.Extensions.Logging;
using Moq;

namespace GarageJolusv.RdwIntegratie.Test.EventListeners;

public class OnderhoudAfgerondEventListenerTests
{
    [Fact]
    public void ApkKeuringHandler_ShouldCall_BuildXmlOnce()
    {
        // Arrange
        var parserMock = new Mock<IXmlParsingService>();
        var connectionMock = new Mock<IRdwConnectionService>();
        var publisherMock = new Mock<IKeuringResultaatPublisher>();
        var loggerMock = new Mock<ILogger<OnderhoudAfgerondEventListener>>();
        var onderhoudsOpdrachtEvent = new OnderhoudsopdrachtAfgerond(Guid.NewGuid())
        {
            AutoId = Guid.NewGuid(),
            Kenteken = "13-BS-RD",
            NaamEigenaar = "Arend Dnera",
            KilometerStand = 12000,
            Keuringsdatum = DateTime.ParseExact("21-10-2025", "dd-MM-yyyy", null)

        };
        
        var sut = new OnderhoudAfgerondEventListener(
            parserMock.Object, 
            connectionMock.Object,
            publisherMock.Object, 
            loggerMock.Object);
        
        // Act
        sut.ApkKeuringHandler(onderhoudsOpdrachtEvent).Wait();
        
        // Assert
        parserMock.Verify(
            x => x.BuildXmlKeuringVerzoek(
                onderhoudsOpdrachtEvent),
            Times.Once);
    }
    
    [Fact]
    public void ApkKeuringHandler_ShouldCall_SendKeuringVerzoekAsyncOnce()
    {
        // Arrange
        var parserMock = new Mock<IXmlParsingService>();
        var xmlResult = new XDocument();
        parserMock
            .Setup(m => m.BuildXmlKeuringVerzoek(
                It.IsAny<OnderhoudsopdrachtAfgerond>()))
            .Returns(xmlResult);

        
        var connectionMock = new Mock<IRdwConnectionService>();
        var publisherMock = new Mock<IKeuringResultaatPublisher>();
        var loggerMock = new Mock<ILogger<OnderhoudAfgerondEventListener>>();
        var onderhoudsOpdrachtEvent = new OnderhoudsopdrachtAfgerond(Guid.NewGuid())
        {
            AutoId = Guid.NewGuid(),
            Kenteken = "13-BS-RD",
            NaamEigenaar = "Arend Dnera",
            KilometerStand = 12000,
            Keuringsdatum = DateTime.ParseExact("21-10-2025", "dd-MM-yyyy", null)

        };
        
        var sut = new OnderhoudAfgerondEventListener(
            parserMock.Object, 
            connectionMock.Object,
            publisherMock.Object, 
            loggerMock.Object);
        
        // Act
        sut.ApkKeuringHandler(onderhoudsOpdrachtEvent).Wait();
        
        // Assert
        connectionMock.Verify(
            x => x.SendKeuringVerzoekAsync(
                xmlResult),
            Times.Once);
    }
    
    [Fact]
    public void ApkKeuringHandler_ShouldCall_IsSelectedForSteekproefOnce()
    {
        // Arrange
        var parserMock = new Mock<IXmlParsingService>();
        var xmlResult = new XDocument();
        parserMock
            .Setup(m => m.BuildXmlKeuringVerzoek(
                It.IsAny<OnderhoudsopdrachtAfgerond>()))
            .Returns(xmlResult);

        parserMock
            .Setup(m => m.IsSelectedForSteekproef(
                It.IsAny<XDocument>()))
            .Returns(true);
        
        var connectionMock = new Mock<IRdwConnectionService>();
        connectionMock
            .Setup(m => m.SendKeuringVerzoekAsync(
                It.IsAny<XDocument>()))
            .ReturnsAsync(xmlResult);
        
        var publisherMock = new Mock<IKeuringResultaatPublisher>();
        var loggerMock = new Mock<ILogger<OnderhoudAfgerondEventListener>>();
        var onderhoudsOpdrachtEvent = new OnderhoudsopdrachtAfgerond(Guid.NewGuid())
        {
            AutoId = Guid.NewGuid(),
            Kenteken = "13-BS-RD",
            NaamEigenaar = "Arend Dnera",
            KilometerStand = 12000,
            Keuringsdatum = DateTime.ParseExact("21-10-2025", "dd-MM-yyyy", null)

        };
        
        var sut = new OnderhoudAfgerondEventListener(
            parserMock.Object, 
            connectionMock.Object,
            publisherMock.Object, 
            loggerMock.Object);
        
        // Act
        sut.ApkKeuringHandler(onderhoudsOpdrachtEvent).Wait();
        
        // Assert
        parserMock.Verify(
            x => x.IsSelectedForSteekproef(
                xmlResult),
            Times.Once);
    }
    
    [Fact]
    public void ApkKeuringHandler_ShouldCall_PublishKeuringVerzoekResultaatWithIsSelectedTrue()
    {
        // Arrange
        var parserMock = new Mock<IXmlParsingService>();
        var xmlResult = new XDocument();
        parserMock
            .Setup(m => m.BuildXmlKeuringVerzoek(
                It.IsAny<OnderhoudsopdrachtAfgerond>()))
            .Returns(xmlResult);

        parserMock
            .Setup(m => m.IsSelectedForSteekproef(
                It.IsAny<XDocument>()))
            .Returns(true);
        
        var connectionMock = new Mock<IRdwConnectionService>();
        connectionMock
            .Setup(m => m.SendKeuringVerzoekAsync(
                It.IsAny<XDocument>()))
            .ReturnsAsync(xmlResult);
        
        var publisherMock = new Mock<IKeuringResultaatPublisher>();
        var loggerMock = new Mock<ILogger<OnderhoudAfgerondEventListener>>();
        var onderhoudsOpdrachtEvent = new OnderhoudsopdrachtAfgerond(Guid.NewGuid())
        {
            AutoId = Guid.NewGuid(),
            Kenteken = "13-BS-RD",
            NaamEigenaar = "Arend Dnera",
            KilometerStand = 12000,
            Keuringsdatum = DateTime.ParseExact("21-10-2025", "dd-MM-yyyy", null)

        };
        
        var sut = new OnderhoudAfgerondEventListener(
            parserMock.Object, 
            connectionMock.Object,
            publisherMock.Object, 
            loggerMock.Object);
        
        // Act
        sut.ApkKeuringHandler(onderhoudsOpdrachtEvent).Wait();
        
        // Assert
        publisherMock.Verify(
            x => x.PublishKeuringVerzoekResultaat(
                It.IsAny<Guid>(),
                It.IsAny<Guid>(),
                true),
            Times.Once);
    }
    
    [Fact]
    public void ApkKeuringHandler_ShouldCall_PublishKeuringVerzoekResultaatWithIsSelectedFalse()
    {
        // Arrange
        var parserMock = new Mock<IXmlParsingService>();
        var xmlResult = new XDocument();
        parserMock
            .Setup(m => m.BuildXmlKeuringVerzoek(
                It.IsAny<OnderhoudsopdrachtAfgerond>()))
            .Returns(xmlResult);

        parserMock
            .Setup(m => m.IsSelectedForSteekproef(
                It.IsAny<XDocument>()))
            .Returns(false);
        
        var connectionMock = new Mock<IRdwConnectionService>();
        connectionMock
            .Setup(m => m.SendKeuringVerzoekAsync(
                It.IsAny<XDocument>()))
            .ReturnsAsync(xmlResult);
        
        var publisherMock = new Mock<IKeuringResultaatPublisher>();
        var loggerMock = new Mock<ILogger<OnderhoudAfgerondEventListener>>();
        var onderhoudsOpdrachtEvent = new OnderhoudsopdrachtAfgerond(Guid.NewGuid())
        {
            AutoId = Guid.NewGuid(),
            Kenteken = "13-BS-RD",
            NaamEigenaar = "Arend Dnera",
            KilometerStand = 12000,
            Keuringsdatum = DateTime.ParseExact("21-10-2025", "dd-MM-yyyy", null)

        };
        
        var sut = new OnderhoudAfgerondEventListener(
            parserMock.Object, 
            connectionMock.Object,
            publisherMock.Object, 
            loggerMock.Object);
        
        // Act
        sut.ApkKeuringHandler(onderhoudsOpdrachtEvent).Wait();
        
        // Assert
        publisherMock.Verify(
            x => x.PublishKeuringVerzoekResultaat(
                It.IsAny<Guid>(),
                It.IsAny<Guid>(),
                false),
            Times.Once);
    }
}

// [EventListener]
//     [Handler("GarageJolusv.OnderhoudService.OnderhoudOpdrachtAfgerond.apk")]
//     public async Task ApkKeuringHandler(OnderhoudsopdrachtAfgerond eventArg)
//     {
//         try
//         {
//             keuringResultaatPublisher.PublishKeuringVerzoekResultaat(
//                 eventArg.CorrelationId, 
//                 eventArg.AutoId, 
//                 isSelectedForSteekproef).Wait();
//         }
//         catch (HttpRequestException httpEx)
//         {
//             logger.LogError(httpEx, "HTTP request failed: {message}", httpEx.Message);
//             throw;
//         }
//         catch (System.Xml.XmlException xmlEx)
//         {
//             logger.LogError(xmlEx, "Response is not valid XML: {message}", xmlEx.Message);
//             throw;
//         }
//         catch (Exception ex)
//         {
//             logger.LogError(ex, "Unexpected error sending keuringsverzoek: {message}", ex.Message);
//             throw;
//         }
//     }
// }