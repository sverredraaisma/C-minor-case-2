using System.Xml.Linq;
using GarageJolusv.CommunicationModels.OnderhoudService.Events;
using GarageJolusv.CommunicationModels.RdwIntegratie.Events;
using GarageJolusv.RdwIntegratie.Models;
using GarageJolusv.RdwIntegratie.Repositories;
using GarageJolusv.RdwIntegratie.Services;
using Microsoft.Extensions.Logging;
using Moq;
using Nijntje.Events;

namespace GarageJolusv.RdwIntegratie.Test.Services;

public class FileStorageServiceTests: IDisposable
{
    public FileStorageServiceTests()
    {
        Environment.SetEnvironmentVariable("VerzoekenPath", "./test-verzoeken");
        Environment.SetEnvironmentVariable("ReactiesPath", "./test-reacties");
    }

    public void Dispose()
    {
        if(Directory.Exists("./test-verzoeken"))
        {
            try
            {
                Directory.Delete("./test-verzoeken", recursive: true);
            }
            catch (UnauthorizedAccessException e)
            {
                throw new UnauthorizedAccessException(e.Message);
            }
        }
        
        if(Directory.Exists("./test-reacties"))
        {
            try
            {
                Directory.Delete("./test-reacties", recursive: true);
            }
            catch (UnauthorizedAccessException e)
            {
                throw new UnauthorizedAccessException(e.Message);
            }
        }
    }
    
    [Fact]
    public void SaveRegistrationFile_ShouldCreateVerzoekenFileDirectory_WhenDirectoryDoesNotExist()
    {
        // Arrange
        var onderhoudsOpdrachtEvent = new OnderhoudsopdrachtAfgerond(Guid.NewGuid())
        {
            AutoId = Guid.NewGuid(),
            Kenteken = "13-BS-RD",
            NaamEigenaar = "Arend Dnera",
            Kilometerstand = 12000,
            Keuringsdatum = DateTime.ParseExact("21-10-2025", "dd-MM-yyyy", null)
        };
        var testDocument = new Mock<XDocument>();
        var repoMock = new Mock<IRegistratieRepository>();
        var sut = new FileStorageService(repoMock.Object, new Mock<ILogger<FileStorageService>>().Object);
        
        // Act
        var startup = Directory.Exists("./test-verzoeken");
        sut.SaveRegistrationFile(testDocument.Object, onderhoudsOpdrachtEvent);
        
        // Assert
        Assert.False(startup);
        Assert.True(Directory.Exists($"./test-verzoeken"));
    }
    
    [Fact]
    public void SaveRegistrationFile_ShouldCreateReactiesFileDirectory_WhenDirectoryDoesNotExist()
    {
        // Arrange
        var onderhoudsOpdrachtEvent = new OnderhoudsopdrachtAfgerond(Guid.NewGuid())
        {
            AutoId = Guid.NewGuid(),
            Kenteken = "13-BS-RD",
            NaamEigenaar = "Arend Dnera",
            Kilometerstand = 12000,
            Keuringsdatum = DateTime.ParseExact("21-10-2025", "dd-MM-yyyy", null)
        };
        var testDocument = new Mock<XDocument>();
        var repoMock = new Mock<IRegistratieRepository>();        
        var sut = new FileStorageService(repoMock.Object, new Mock<ILogger<FileStorageService>>().Object);

        
        // Act
        var startup = Directory.Exists("./test-reacties");
        sut.SaveAanvraagReactieFile(testDocument.Object, onderhoudsOpdrachtEvent, Guid.Empty, true);
        
        // Assert
        Assert.False(startup);
        Assert.True(Directory.Exists($"./test-reacties"));
    }
    
    [Fact]
    public void SaveRegistrationFile_ShouldCreateValidRegistratieVerzoek()
    {
        // Arrange
        var onderhoudsOpdrachtEvent = new OnderhoudsopdrachtAfgerond(Guid.NewGuid())
        {
            AutoId = Guid.NewGuid(),
            Kenteken = "13-BS-RD",
            NaamEigenaar = "Arend Dnera",
            Kilometerstand = 12000,
            Keuringsdatum = DateTime.ParseExact("21-10-2025", "dd-MM-yyyy", null)
        };
        var auto = new Mock<Auto>().Object;
        var testDocument = new Mock<XDocument>();
        var repoMock = new Mock<IRegistratieRepository>();
        repoMock.Setup(m => m.GetAuto(onderhoudsOpdrachtEvent))
                .Returns(auto);
        RegistratieVerzoek verzoek = new RegistratieVerzoek();
        repoMock.Setup(m => m.SaveRegistratieVerzoek(
                It.IsAny<RegistratieVerzoek>()))
            .Callback<RegistratieVerzoek>(registratieVerzoek =>
            {
                verzoek = registratieVerzoek;
            });
        
        var sut = new FileStorageService(repoMock.Object, new Mock<ILogger<FileStorageService>>().Object);
        
        // Act
        var result = sut.SaveRegistrationFile(testDocument.Object, onderhoudsOpdrachtEvent);
        
        // Assert
        Assert.True(File.Exists($"./test-verzoeken/21-10-2025-13-BS-RD-{onderhoudsOpdrachtEvent.CorrelationId}.xml"));
        Assert.Equal(result, verzoek.Id);
        Assert.Equal($"21-10-2025-13-BS-RD-{onderhoudsOpdrachtEvent.CorrelationId}.xml", verzoek.FilePath);
        Assert.Equal(onderhoudsOpdrachtEvent.Keuringsdatum.ToUniversalTime(), verzoek.RegistratieDatum);
        Assert.Equal(auto, verzoek.Auto);
    }

}
