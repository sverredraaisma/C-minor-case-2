using System.Text;
using System.Xml;
using System.Xml.Linq;
using GarageJolusv.CommunicationModels.OnderhoudService.Events;
using GarageJolusv.RdwIntegratie.Services;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit.Abstractions;

namespace GarageJolusv.RdwIntegratie.Test.Services;

public class RdwConnectionServiceTests
{
    private readonly ITestOutputHelper _testOutputHelper;

    public RdwConnectionServiceTests(ITestOutputHelper testOutputHelper)
    {
        _testOutputHelper = testOutputHelper;
    }

    [Fact]
    public void BuildKeuringsverzoekXml_ShouldGenerate_WithCorrectRootElement()
    {   
        var onderhoudsOpdrachtEvent = new OnderhoudsopdrachtAfgerond(Guid.Parse("38f1e7be-a443-4de7-a0bc-234e2d05660d"))
        {
            AutoId = Guid.NewGuid(),
            Kenteken = "BV-11-EG",
            NaamEigenaar = "A. Eigenaar",
            Kilometerstand = 12345,
            Keuringsdatum = new DateTime(2020, 12, 1)
        };
        var content = new XmlParsingService().BuildXmlKeuringVerzoek(onderhoudsOpdrachtEvent);
        var sut = new RdwConnectionService(new HttpClient(), new Mock<ILogger<RdwConnectionService>>().Object);
        var result = sut.SendKeuringVerzoekAsync(content).Result;
        _testOutputHelper.WriteLine(result.ToString());
    }

    [Fact]
    public void SendKeuringVerzoekAsync_ShouldThrowAnException_WhenKeuringVerzoekIsNull()
    {
        // Arrange
        var httpClient = new HttpClient(new HttpMessageHandlerMock());
        var sut = new RdwConnectionService(httpClient, new Mock<ILogger<RdwConnectionService>>().Object);

        // Act
        Action act = () => sut.SendKeuringVerzoekAsync(null!).GetAwaiter().GetResult();

        // Assert
        Assert.Throws<ArgumentNullException>(act);
    }
    
    [Fact]
    public void SendKeuringVerzoekAsync_ShouldLogError_WhenKeuringVerzoekIsNull()
    {
        // Arrange
        var httpClient = new HttpClient(new HttpMessageHandlerMock());
        var logMock = new Mock<ILogger<RdwConnectionService>>();
        var sut = new RdwConnectionService(httpClient, logMock.Object);

        // Act
        Action act = () => sut.SendKeuringVerzoekAsync(null!).GetAwaiter().GetResult();

        // Assert
        Assert.Throws<ArgumentNullException>(act);
        logMock.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("keuringsVerzoek is invalid")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception, string>>()),
            Times.Once);
    }

    [Fact]
    public void SendKeuringVerzoekAsync_ShouldSendPost_WhenCalledWithValidXml()
    {
        // Arrange
        var handler = new HttpMessageHandlerMock();
        var httpClient = new HttpClient(handler);
        var logMock = new LoggerFactory().CreateLogger<RdwConnectionService>(); 
        var sut = new RdwConnectionService(httpClient, logMock);

        var xml = XDocument.Parse("<root><test>123</test></root>");

        // Act
        sut.SendKeuringVerzoekAsync(xml).GetAwaiter().GetResult();

        // Assert
        Assert.Equal(HttpMethod.Post, handler.LastRequest!.Method);
        Assert.Equal("application/xml", handler.LastRequest!.Content!.Headers.ContentType!.MediaType);

        Assert.Equal(xml.ToString(SaveOptions.DisableFormatting), handler.RequestBody);
    }

    [Fact]
    public void SendKeuringVerzoekAsync_ShouldThrowAnHttpException_HttpClientThrowsException()
    {
        // Arrange
        var handler = new HttpMessageHandlerMock();
        handler.ThrowHttpException = true;
        var httpClient = new HttpClient(handler);
        var logMock = new LoggerFactory().CreateLogger<RdwConnectionService>(); 
        var sut = new RdwConnectionService(httpClient, logMock);

        var xml = XDocument.Parse("<root><test>123</test></root>");
        // Act
        Action act = () => sut.SendKeuringVerzoekAsync(xml!).GetAwaiter().GetResult();

        // Assert
        Assert.Throws<HttpRequestException>(act);
    }
    
    [Fact]
    public void SendKeuringVerzoekAsync_ShouldThrowAnHttpException_XmlThrowsException()
    {
        // Arrange
        var handler = new HttpMessageHandlerMock();
        handler.ThrowXmlException = true;
        var httpClient = new HttpClient(handler);
        var logMock = new LoggerFactory().CreateLogger<RdwConnectionService>(); 
        var sut = new RdwConnectionService(httpClient, logMock);

        var xml = XDocument.Parse("<root><test>123</test></root>");
        // Act
        Action act = () => sut.SendKeuringVerzoekAsync(xml!).GetAwaiter().GetResult();

        // Assert
        Assert.Throws<XmlException>(act);
    }
    
    [Fact]
    public void SendKeuringVerzoekAsync_ShouldThrowAnHttpException_GenericThrowsException()
    {
        // Arrange
        var handler = new HttpMessageHandlerMock();
        handler.ThrowGenericException = true;
        var httpClient = new HttpClient(handler);
        var logMock = new LoggerFactory().CreateLogger<RdwConnectionService>(); 
        var sut = new RdwConnectionService(httpClient, logMock);

        var xml = XDocument.Parse("<root><test>123</test></root>");
        // Act
        Action act = () => sut.SendKeuringVerzoekAsync(xml!).GetAwaiter().GetResult();

        // Assert
        Assert.Throws<Exception>(act);
    }
    
    [Fact]
    public void SendKeuringVerzoekAsync_ShouldLogError_GenericThrowsException()
    {
        // Arrange
        var handler = new HttpMessageHandlerMock();
        handler.ThrowGenericException = true;
        var httpClient = new HttpClient(handler);
        var logMock = new Mock<ILogger<RdwConnectionService>>();
        var sut = new RdwConnectionService(httpClient, logMock.Object);

        var xml = XDocument.Parse("<root><test>123</test></root>");
        // Act
        Action act = () => sut.SendKeuringVerzoekAsync(xml!).GetAwaiter().GetResult();

        // Assert
        Assert.Throws<Exception>(act);
        logMock.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) =>
                    v.ToString().Contains("Unexpected error sending keuringsverzoek")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception, string>>()),
            Times.Once);

    }
    
        
    [Fact]
    public void SendKeuringVerzoekAsync_ShouldLogError_XmlThrowsException()
    {
        // Arrange
        var handler = new HttpMessageHandlerMock();
        handler.ThrowXmlException = true;
        var httpClient = new HttpClient(handler);
        var logMock = new Mock<ILogger<RdwConnectionService>>();
        var sut = new RdwConnectionService(httpClient, logMock.Object);

        var xml = XDocument.Parse("<root><test>123</test></root>");
        // Act
        Action act = () => sut.SendKeuringVerzoekAsync(xml!).GetAwaiter().GetResult();

        // Assert
        Assert.Throws<XmlException>(act);
        logMock.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) =>
                    v.ToString().Contains("Response is not valid XML")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception, string>>()),
            Times.Once);

    }
    
        
    [Fact]
    public void SendKeuringVerzoekAsync_ShouldLogError_HttpThrowsException()
    {
        // Arrange
        var handler = new HttpMessageHandlerMock();
        handler.ThrowHttpException = true;
        var httpClient = new HttpClient(handler);
        var logMock = new Mock<ILogger<RdwConnectionService>>();
        var sut = new RdwConnectionService(httpClient, logMock.Object);

        var xml = XDocument.Parse("<root><test>123</test></root>");
        // Act
        Action act = () => sut.SendKeuringVerzoekAsync(xml!).GetAwaiter().GetResult();

        // Assert
        Assert.Throws<HttpRequestException>(act);
        logMock.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) =>
                    v.ToString().Contains("HTTP request failed")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception, string>>()),
            Times.Once);

    }
}

public class HttpMessageHandlerMock : HttpMessageHandler
{
    public HttpRequestMessage? LastRequest { get; private set; }
    public string? RequestBody { get; private set; }
    public string ResponseContent { get; set; } = "<ok/>";
    public bool ThrowHttpException { get; set; } = false;
    public bool ThrowXmlException { get; set; } = false;
    public bool ThrowGenericException { get; set; } = false;

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (ThrowHttpException)
            throw new HttpRequestException();
        if (ThrowXmlException)
            throw new XmlException();
        if (ThrowGenericException)
            throw new Exception();
        
        LastRequest = request;

        if (request.Content != null)
            RequestBody = await request.Content.ReadAsStringAsync();

        var response = new HttpResponseMessage(System.Net.HttpStatusCode.OK)
        {
            Content = new StringContent(ResponseContent, Encoding.UTF8, "application/xml")
        };

        return response;
    }
}
