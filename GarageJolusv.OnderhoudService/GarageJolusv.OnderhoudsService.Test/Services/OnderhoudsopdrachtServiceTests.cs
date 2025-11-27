using GarageJolusv.CommunicationModels.AutoAdministratieService.Models;
using GarageJolusv.CommunicationModels.OnderhoudService.Commands;
using GarageJolusv.CommunicationModels.OnderhoudService.Models;
using GarageJolusv.OnderhoudService;
using GarageJolusv.OnderhoudService.Models;
using GarageJolusv.OnderhoudService.Publishers;
using GarageJolusv.OnderhoudService.Repositories;
using GarageJolusv.OnderhoudService.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace GarageJolusv.OnderhoudsService.Test.Services;

public class OnderhoudsopdrachtServiceTests
{
    [Fact]
    public void OnderhoudsopdrachtService_CreateOnderhoudsopdracht_ShouldWork()
    {
        // Arrange
        var mockRepository = new Mock<IOnderhoudRepository>();
        var mockPublisher = new Mock<IOnderhoudsopdrachtPublisher>();
        var service = new OnderhoudsopdrachtService(mockRepository.Object, mockPublisher.Object, NullLogger<OnderhoudsopdrachtService>.Instance);

        var onderhoudsopdracht = new Onderhoudsopdracht
        {
            AutoId = Guid.NewGuid(),
            Kenteken = "AB-123-CD",
            NaamEigenaar = "Jan Jansen",
            Kilometerstand = 50000,
            Telefoonnummer = null,
            Merk = null,
            Type = null,
            MotorType = "",
            Onderhoudsomschrijving = null
        };

        // Act
        service.CreateOnderhoudsopdracht(onderhoudsopdracht);

        // Assert
        mockRepository.Verify(r => r.Create(onderhoudsopdracht), Times.Once);
    }

    [Fact]
    public void OnderhoudsopdrachtService_CreateOnderhoudsopdracht_NullArgument_ShouldThrow()
    {
        // Arrange
        var mockRepository = new Mock<IOnderhoudRepository>();
        var mockPublisher = new Mock<IOnderhoudsopdrachtPublisher>();
        var service = new OnderhoudsopdrachtService(mockRepository.Object, mockPublisher.Object, NullLogger<OnderhoudsopdrachtService>.Instance);
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => service.CreateOnderhoudsopdracht(null!));
    }

    [Fact]
    public void OnderhoudsopdrachtService_CreateOnderhoudsopdracht_ShouldLogInformation()
    {
        // Arrange
        var mockRepository = new Mock<IOnderhoudRepository>();
        var mockPublisher = new Mock<IOnderhoudsopdrachtPublisher>();
        var mockLogger = new Mock<ILogger<OnderhoudsopdrachtService>>();
        var service = new OnderhoudsopdrachtService(mockRepository.Object, mockPublisher.Object, mockLogger.Object);
        var onderhoudsopdracht = new Onderhoudsopdracht
        {
            AutoId = Guid.NewGuid(),
            Kenteken = "AB-123-CD",
            NaamEigenaar = "Jan Jansen",
            Kilometerstand = 50000,
            Telefoonnummer = null,
            Merk = null,
            Type = null,
            MotorType = "",
            Onderhoudsomschrijving = null
        };
        // Act
        service.CreateOnderhoudsopdracht(onderhoudsopdracht);
        // Assert
        mockLogger.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Onderhoudsopdracht created for AutoId")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public void OnderhoudsopdrachtService_GetAllOnderhoudsopdrachten_ShouldReturnList()
    {
        // Arrange
        var mockRepository = new Mock<IOnderhoudRepository>();
        var mockPublisher = new Mock<IOnderhoudsopdrachtPublisher>();
        var service = new OnderhoudsopdrachtService(mockRepository.Object, mockPublisher.Object, NullLogger<OnderhoudsopdrachtService>.Instance);
        var expectedOpdrachten = new List<Onderhoudsopdracht>
        {
            new Onderhoudsopdracht
            {
                AutoId = Guid.NewGuid(),
                Kenteken = "AB-123-CD",
                NaamEigenaar = "Jan Jansen",
                Kilometerstand = 50000,
                Telefoonnummer = null,
                Merk = null,
                Type = null,
                MotorType = "",
                Onderhoudsomschrijving = null
            },
            new Onderhoudsopdracht
            {
                AutoId = Guid.NewGuid(),
                Kenteken = "EF-456-GH",
                NaamEigenaar = "Piet Pietersen",
                Kilometerstand = 75000,
                Telefoonnummer = null,
                Merk = null,
                Type = null,
                MotorType = "",
                Onderhoudsomschrijving = null
            }
        };
        mockRepository.Setup(r => r.GetAll()).Returns(expectedOpdrachten);

        // Act
        var result = service.GetAllOnderhoudsopdrachten();

        // Assert
        Assert.Equal(expectedOpdrachten, result);

        mockRepository.Verify(r => r.GetAll(), Times.Once);
    }

    [Fact]
    public void OnderhoudsopdrachtService_OnderhoudsopdrachtAfgerond_ShouldUpdateStatusAndPublishEvent()
    {
        // Arrange
        var mockRepository = new Mock<IOnderhoudRepository>();
        var mockPublisher = new Mock<IOnderhoudsopdrachtPublisher>();
        var service = new OnderhoudsopdrachtService(mockRepository.Object, mockPublisher.Object, NullLogger<OnderhoudsopdrachtService>.Instance);
        var onderhoudsopdracht = new Onderhoudsopdracht
        {
            AutoId = Guid.NewGuid(),
            Kenteken = "AB-123-CD",
            NaamEigenaar = "Jan Jansen",
            Kilometerstand = 50000,
            Telefoonnummer = null,
            Merk = null,
            Type = null,
            MotorType = "",
            Onderhoudsomschrijving = null
        };
        mockRepository.Setup(r => r.GetByAutoId(onderhoudsopdracht.AutoId)).Returns(onderhoudsopdracht);

        // Act
        var result = service.OnderhoudsOpdrachtAfronden(onderhoudsopdracht.AutoId).GetAwaiter().GetResult();

        // Assert
        mockPublisher.Verify(p => p.PublishOnderhoudsopdrachtAfgerond(onderhoudsopdracht), Times.Once);
        mockRepository.Verify(r => r.UpdateStatusAsync(onderhoudsopdracht.AutoId, OnderhoudsopdrachtStatus.Afgerond), Times.Once);

        Assert.NotNull(result);
        Assert.IsType<Response>(result);
        Assert.True(result.Success);
        Assert.Equal("Onderhoudsopdracht succesvol afgerond", result.Message);
    }

    [Fact]
    public async Task OnderhoudsopdrachtService_OnderhoudsopdrachtAfgerond_NonExistentAutoId_ShouldThrow()
    {
        // Arrange
        var mockRepository = new Mock<IOnderhoudRepository>();
        var mockPublisher = new Mock<IOnderhoudsopdrachtPublisher>();
        var service = new OnderhoudsopdrachtService(mockRepository.Object, mockPublisher.Object, NullLogger<OnderhoudsopdrachtService>.Instance);
        var nonExistentAutoId = Guid.NewGuid();
        mockRepository.Setup(r => r.GetByAutoId(nonExistentAutoId)).Returns((Onderhoudsopdracht?)null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(async () =>
        {
            await service.OnderhoudsOpdrachtAfronden(nonExistentAutoId);
        });

        Assert.Equal($"Onderhoudsopdracht with AutoId {nonExistentAutoId} not found.", exception.Message);
    }

    [Fact]
    public async Task OnderhoudsopdrachtService_OnderhoudsopdrachtAfgerond_ShouldLogInformation()
    {
        // Arrange
        var mockRepository = new Mock<IOnderhoudRepository>();
        var mockPublisher = new Mock<IOnderhoudsopdrachtPublisher>();
        var mockLogger = new Mock<ILogger<OnderhoudsopdrachtService>>();
        var service = new OnderhoudsopdrachtService(mockRepository.Object, mockPublisher.Object, mockLogger.Object);
        var onderhoudsopdracht = new Onderhoudsopdracht
        {
            AutoId = Guid.NewGuid(),
            Kenteken = "AB-123-CD",
            NaamEigenaar = "Jan Jansen",
            Kilometerstand = 50000,
            Telefoonnummer = null,
            Merk = null,
            Type = null,
            MotorType = "",
            Onderhoudsomschrijving = null
        };
        mockRepository.Setup(r => r.GetByAutoId(onderhoudsopdracht.AutoId)).Returns(onderhoudsopdracht);
        // Act
        await service.OnderhoudsOpdrachtAfronden(onderhoudsopdracht.AutoId);
        // Assert
        mockLogger.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Onderhoudsopdracht afgerond for AutoId")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task OnderhoudsopdrachtService_OnderhoudsOpdrachtStarten_ShouldUpdateStatusAndPublishEvent()
    {
        // Arrange
        var mockRepository = new Mock<IOnderhoudRepository>();
        var mockPublisher = new Mock<IOnderhoudsopdrachtPublisher>();
        var service = new OnderhoudsopdrachtService(mockRepository.Object, mockPublisher.Object, NullLogger<OnderhoudsopdrachtService>.Instance);
        var onderhoudsopdracht = new Onderhoudsopdracht
        {
            AutoId = Guid.NewGuid(),
            Kenteken = "ABC123",
            NaamEigenaar = "Jan Jansen",
            Kilometerstand = 150000,
            Status = OnderhoudsopdrachtStatus.InUitvoering,
            Telefoonnummer = "0611899135",
            Merk = "Volvo",
            Type = "D10",
            MotorType = "Benzine",
            Onderhoudsomschrijving = "Geen onderhoud",
            IsApkKeuring = true
        };

        mockRepository.Setup(r => r.GetByAutoId(onderhoudsopdracht.AutoId)).Returns(onderhoudsopdracht);
        var opdrachtStarten = new OnderhoudsopdrachtStarten
        {
            MonteurKilometerstand = 50500
        };

        // Act
        var result = await service.OnderhoudsOpdrachtStarten(onderhoudsopdracht.AutoId, opdrachtStarten);

        // Assert
        mockPublisher.Verify(p => p.PublishOnderhoudsopdrachtGestart(onderhoudsopdracht.AutoId), Times.Once);
        mockRepository.Verify(r => r.UpdateAsync(It.Is<Onderhoudsopdracht>(o =>  o.Status == OnderhoudsopdrachtStatus.InUitvoering)), Times.Once);

        Assert.NotNull(result);
        Assert.IsType<Response>(result);
        Assert.True(result.Success);
        Assert.Equal("Onderhoudsopdracht gestart voor: " + onderhoudsopdracht.Kenteken, result.Message);
    }

    [Fact]
    public async Task OnderhoudsopdrachtService_OnderhoudsOpdrachtStarten_NullArgument_ShouldThrow()
    {
        // Arrange
        var mockRepository = new Mock<IOnderhoudRepository>();
        var mockPublisher = new Mock<IOnderhoudsopdrachtPublisher>();
        var service = new OnderhoudsopdrachtService(mockRepository.Object, mockPublisher.Object, NullLogger<OnderhoudsopdrachtService>.Instance);
        var autoId = Guid.NewGuid();

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
        {
            await service.OnderhoudsOpdrachtStarten(autoId, null!);
        });
    }

    [Fact]
    public async Task OnderhoudsopdrachtService_OnderhoudsOpdrachtStarten_NonExistentAutoId_ShouldThrow()
    {
        // Arrange
        var mockRepository = new Mock<IOnderhoudRepository>();
        var mockPublisher = new Mock<IOnderhoudsopdrachtPublisher>();
        var service = new OnderhoudsopdrachtService(mockRepository.Object, mockPublisher.Object, NullLogger<OnderhoudsopdrachtService>.Instance);
        var nonExistentAutoId = Guid.NewGuid();
        mockRepository.Setup(r => r.GetByAutoId(nonExistentAutoId)).Returns((Onderhoudsopdracht?)null);
        var opdrachtStarten = new OnderhoudsopdrachtStarten
        {
            MonteurKilometerstand = 60000
        };
        // Act & Assert
        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(async () =>
        {
            await service.OnderhoudsOpdrachtStarten(nonExistentAutoId, opdrachtStarten);
        });
        Assert.Equal($"Onderhoudsopdracht with AutoId {nonExistentAutoId} not found.", exception.Message);
    }
    
    [Fact]
    public async Task StartGegevensToevoegen_ShouldThrow_WhenInputIsNull()
    {
        // Arrange
        var repositoryMock = new Mock<IOnderhoudRepository>();
        var publisherMock = new Mock<IOnderhoudsopdrachtPublisher>();
        var loggerMock = new Mock<ILogger<OnderhoudsopdrachtService>>();

        var sut = new OnderhoudsopdrachtService(
            repositoryMock.Object,
            publisherMock.Object,
            loggerMock.Object
        );
        var autoId = Guid.NewGuid();

        // Act + Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() =>
            sut.StartGegevensToevoegen(autoId, null));
    }

    [Fact]
    public async Task StartGegevensToevoegen_ShouldThrow_WhenOnderhoudsopdrachtNotFound()
    {
        // Arrange
        var repositoryMock = new Mock<IOnderhoudRepository>();
        var publisherMock = new Mock<IOnderhoudsopdrachtPublisher>();
        var loggerMock = new Mock<ILogger<OnderhoudsopdrachtService>>();

        var sut = new OnderhoudsopdrachtService(
            repositoryMock.Object,
            publisherMock.Object,
            loggerMock.Object
        );
        var autoId = Guid.NewGuid();
        repositoryMock
            .Setup(r => r.GetByAutoId(autoId))
            .Returns((Onderhoudsopdracht)null);

        var model = new OnderhoudsopdrachtStarten { MonteurKilometerstand = 10000 };

        // Act + Assert
        var ex = await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            sut.StartGegevensToevoegen(autoId, model));

        Assert.Contains(autoId.ToString(), ex.Message);
    }

    [Fact]
    public async Task StartGegevensToevoegen_ShouldUpdateKilometers_AndPublishEvent()
    {
        // Arrange
        var repositoryMock = new Mock<IOnderhoudRepository>();
        var publisherMock = new Mock<IOnderhoudsopdrachtPublisher>();
        var loggerMock = new Mock<ILogger<OnderhoudsopdrachtService>>();

        var sut = new OnderhoudsopdrachtService(
            repositoryMock.Object,
            publisherMock.Object,
            loggerMock.Object
        );
        var autoId = Guid.NewGuid();

        var opdracht = new Onderhoudsopdracht
        {
            Id = 1,
            AutoId = autoId,
            Kenteken = "ABC123",
            NaamEigenaar = "Jan Jansen",
            Kilometerstand = 150000,
            Status = OnderhoudsopdrachtStatus.InUitvoering,
            Telefoonnummer = "0611899135",
            Merk = "Volvo",
            Type = "D10",
            MotorType = "Benzine",
            Onderhoudsomschrijving = "Geen onderhoud"
        };
        repositoryMock
            .Setup(r => r.GetByAutoId(autoId))
            .Returns(opdracht);

        var request = new OnderhoudsopdrachtStarten
        {
            MonteurKilometerstand = 123456
        };

        // Act
        var response = await sut.StartGegevensToevoegen(autoId, request);
        Assert.Equal(123456, (int) opdracht.MonteurKilometerstand);
        repositoryMock.Verify(r => r.UpdateAsync(opdracht), Times.Once);
        publisherMock.Verify(p => p.PublishOnderhoudsopdrachtGestart(autoId), Times.Once);
        Assert.True(response.Success);
        Assert.Contains("ABC123", response.Message);
    }
    
    [Fact]
    public void AddWerkzaamheidToOnderhoudsOpdracht_ShouldCallRepository()
    {
        // Arrange
        var repositoryMock = new Mock<IOnderhoudRepository>();
        var publisherMock = new Mock<IOnderhoudsopdrachtPublisher>();
        var loggerMock = new Mock<ILogger<OnderhoudsopdrachtService>>();

        var sut = new OnderhoudsopdrachtService(
            repositoryMock.Object,
            publisherMock.Object,
            loggerMock.Object
        );
        var autoId = Guid.NewGuid();
        var werkzaamheidId = Guid.NewGuid();

        // Act
        sut.AddWerkzaamheidToOnderhoudsOpdracht(autoId, werkzaamheidId);

        // Assert
        repositoryMock.Verify(r =>
                r.AddWerkzaamheidToOnderhoudsOpdracht(autoId, werkzaamheidId),
            Times.Once);
    }

    [Fact]
    public void AddUurtariefWerkzaamheidToOnderhoudsOpdracht_ShouldCallRepository()
    {
        // Arrange
        var repositoryMock = new Mock<IOnderhoudRepository>();
        var publisherMock = new Mock<IOnderhoudsopdrachtPublisher>();
        var loggerMock = new Mock<ILogger<OnderhoudsopdrachtService>>();

        var sut = new OnderhoudsopdrachtService(
            repositoryMock.Object,
            publisherMock.Object,
            loggerMock.Object
        );
        var command = new AddUurtariefWerkzaamheidToOnderhoudsopdracht
        {
            AutoId = Guid.NewGuid(),
            WerkzaamheidId = Guid.NewGuid(),
            Beschrijving = "Test",
            Minuten = 30,
            Uren = 1
        };

        // Act
        sut.AddUurtariefWerkzaamheidToOnderhoudsOpdracht(command);

        // Assert
        repositoryMock.Verify(r =>
                r.AddUurtariefWerkzaamheidToOnderhoudsOpdracht(command),
            Times.Once);
    }

    [Fact]
    public void GetById_ShouldCallRepository()
    {
        // Arrange
        var repositoryMock = new Mock<IOnderhoudRepository>();
        var publisherMock = new Mock<IOnderhoudsopdrachtPublisher>();
        var loggerMock = new Mock<ILogger<OnderhoudsopdrachtService>>();

        var sut = new OnderhoudsopdrachtService(
            repositoryMock.Object,
            publisherMock.Object,
            loggerMock.Object
        );

        // Act
        sut.GetById(Guid.NewGuid());

        // Assert
        repositoryMock.Verify(r =>
                r.GetByAutoId(It.IsAny<Guid>()),
            Times.Once);
    }
}