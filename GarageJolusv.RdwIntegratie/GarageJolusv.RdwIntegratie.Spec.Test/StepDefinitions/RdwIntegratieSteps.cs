using GarageJolusv.CommunicationModels.OnderhoudService.Events;
using GarageJolusv.RdwIntegratie.EventListeners;
using GarageJolusv.RdwIntegratie.Models;
using GarageJolusv.RdwIntegratie.Publishers;
using GarageJolusv.RdwIntegratie.Repositories;
using GarageJolusv.RdwIntegratie.Services;
using GarageJolusv.RdwIntegratie.EFMappings;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.EntityFrameworkCore;
using Moq;
using System.Net;
using System.Text;

namespace GarageJolusv.RdwIntegratie.Spec.Test.StepDefinitions;

[Binding]
public class RdwIntegratieSteps : IDisposable
{
    private ScenarioContext scenarioContext;
    private readonly OnderhoudAfgerondEventListener onderhoudAfgerondEventListener;

    private readonly Mock<IKeuringResultaatPublisher> keuringResultaatPublisherMock;
    private readonly IRegistratieRepository registratieRepository;
    private readonly RdwRegistratieContext dbContext;
    private readonly HttpClient httpClient;

    public RdwIntegratieSteps(ScenarioContext scenarioContext)
    {
        this.scenarioContext = scenarioContext;

        httpClient = new HttpClient()
        {
            BaseAddress = new Uri("https://apkservicerdw.hu.minor.infosupport.dev")
        };

        var options = new DbContextOptionsBuilder<RdwRegistratieContext>()
            .UseSqlite("DataSource=:memory:")
            .Options;

        dbContext = new RdwRegistratieContext(options);
        dbContext.Database.OpenConnection();
        dbContext.Database.EnsureCreated();

        registratieRepository = new RegistratieRepository(dbContext);

        keuringResultaatPublisherMock = new Mock<IKeuringResultaatPublisher>();

        onderhoudAfgerondEventListener = new OnderhoudAfgerondEventListener(
            new XmlParsingService(),
            new RdwConnectionService(httpClient, NullLogger<RdwConnectionService>.Instance),
            keuringResultaatPublisherMock.Object,
            new FileStorageService(registratieRepository, NullLogger<FileStorageService>.Instance),
            NullLogger<OnderhoudAfgerondEventListener>.Instance);
    }

    [Given("this APK onderhoudsopdracht:")]
    public void GivenThisAPKOnderhoudsbeurt(Table table)
    {
        var onderhoudsopdracht = new OnderhoudsopdrachtAfgerond(Guid.NewGuid())
        {
            AutoId = Guid.Parse(table.Rows[0]["AutoId"]),
            Kenteken = table.Rows[0]["Kenteken"],
            NaamEigenaar = table.Rows[0]["NaamEigenaar"],
            Kilometerstand = uint.Parse(table.Rows[0]["Kilometerstand"]),
            Keuringsdatum = DateTime.Parse(table.Rows[0]["Keuringsdatum"])
        };

        scenarioContext["Onderhoudsopdracht"] = onderhoudsopdracht;
    }

    [When("the APK onderhoudsopdracht is completed")]
    public async Task WhenTheAPKOnderhoudsopdrachtIsCompleted()
    {
        var onderhoudsopdracht = scenarioContext.Get<OnderhoudsopdrachtAfgerond>("Onderhoudsopdracht");

        await onderhoudAfgerondEventListener.ApkKeuringHandler(onderhoudsopdracht);
    }

    [Then("the APK keuring should be registered with the RDW system")]
    public void ThenTheAPKKeuringShouldBeRegisteredWithTheRDWSystem()
    {
        var verzoeken = dbContext.RegistratieVerzoeken.ToList();
        Assert.Single(verzoeken);
    }

    [Then("the details sent to the RDW system should be:")]
    public void ThenTheDetailsSentToTheRDWSystemShouldBe(Table table)
    {
        var verzoek = dbContext.RegistratieVerzoeken
            .Include(rv => rv.Auto)
            .Single();

        Assert.Equal(table.Rows[0]["Kenteken"], verzoek.Auto.Kenteken);
        Assert.Equal(table.Rows[0]["NaamEigenaar"], verzoek.Auto.NaamEigenaar);
        Assert.Equal(DateTime.Parse(table.Rows[0]["Keuringsdatum"]).ToUniversalTime(), verzoek.RegistratieDatum);
    }

    [Then("the confirmation message from the RDW system should be successful")]
    public void ThenAConfirmationMessageShouldBeSuccessfullyReceivedFromTheRDWSystem()
    {
        var reacties = dbContext.RegistratieReacties.ToList();

        Assert.Single(reacties);
    }

    public void Dispose()
    {
        httpClient?.Dispose();
        dbContext?.Database.CloseConnection();
        dbContext?.Dispose();
    }

    private class TestHttpMessageHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> _handler;

        public TestHttpMessageHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> handler)
        {
            _handler = handler;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return _handler(request, cancellationToken);
        }
    }
}
