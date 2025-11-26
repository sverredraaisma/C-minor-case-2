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
        var mockRepository = new Mock<IOnderhoudsopdrachtRepository>();
        var mockPublisher = new Mock<IOnderhoudsopdrachtPublisher>();
        var service = new OnderhoudsopdrachtService(mockRepository.Object, mockPublisher.Object, NullLogger<OnderhoudsopdrachtService>.Instance);

        var onderhoudsopdracht = new Onderhoudsopdracht
        {
            AutoId = Guid.NewGuid(),
            Kenteken = "AB-123-CD",
            NaamEigenaar = "Jan Jansen",
            Kilometerstand = 50000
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
        var mockRepository = new Mock<IOnderhoudsopdrachtRepository>();
        var mockPublisher = new Mock<IOnderhoudsopdrachtPublisher>();
        var service = new OnderhoudsopdrachtService(mockRepository.Object, mockPublisher.Object, NullLogger<OnderhoudsopdrachtService>.Instance);
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => service.CreateOnderhoudsopdracht(null!));
    }

    [Fact]
    public void OnderhoudsopdrachtService_CreateOnderhoudsopdracht_ShouldLogInformation()
    {
        // Arrange
        var mockRepository = new Mock<IOnderhoudsopdrachtRepository>();
        var mockPublisher = new Mock<IOnderhoudsopdrachtPublisher>();
        var mockLogger = new Mock<ILogger<OnderhoudsopdrachtService>>();
        var service = new OnderhoudsopdrachtService(mockRepository.Object, mockPublisher.Object, mockLogger.Object);
        var onderhoudsopdracht = new Onderhoudsopdracht
        {
            AutoId = Guid.NewGuid(),
            Kenteken = "AB-123-CD",
            NaamEigenaar = "Jan Jansen",
            Kilometerstand = 50000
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
        var mockRepository = new Mock<IOnderhoudsopdrachtRepository>();
        var mockPublisher = new Mock<IOnderhoudsopdrachtPublisher>();
        var service = new OnderhoudsopdrachtService(mockRepository.Object, mockPublisher.Object, NullLogger<OnderhoudsopdrachtService>.Instance);
        var expectedOpdrachten = new List<Onderhoudsopdracht>
        {
            new Onderhoudsopdracht
            {
                AutoId = Guid.NewGuid(),
                Kenteken = "AB-123-CD",
                NaamEigenaar = "Jan Jansen",
                Kilometerstand = 50000
            },
            new Onderhoudsopdracht
            {
                AutoId = Guid.NewGuid(),
                Kenteken = "EF-456-GH",
                NaamEigenaar = "Piet Pietersen",
                Kilometerstand = 75000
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
        var mockRepository = new Mock<IOnderhoudsopdrachtRepository>();
        var mockPublisher = new Mock<IOnderhoudsopdrachtPublisher>();
        var service = new OnderhoudsopdrachtService(mockRepository.Object, mockPublisher.Object, NullLogger<OnderhoudsopdrachtService>.Instance);
        var onderhoudsopdracht = new Onderhoudsopdracht
        {
            AutoId = Guid.NewGuid(),
            Kenteken = "AB-123-CD",
            NaamEigenaar = "Jan Jansen",
            Kilometerstand = 50000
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
        var mockRepository = new Mock<IOnderhoudsopdrachtRepository>();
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
        var mockRepository = new Mock<IOnderhoudsopdrachtRepository>();
        var mockPublisher = new Mock<IOnderhoudsopdrachtPublisher>();
        var mockLogger = new Mock<ILogger<OnderhoudsopdrachtService>>();
        var service = new OnderhoudsopdrachtService(mockRepository.Object, mockPublisher.Object, mockLogger.Object);
        var onderhoudsopdracht = new Onderhoudsopdracht
        {
            AutoId = Guid.NewGuid(),
            Kenteken = "AB-123-CD",
            NaamEigenaar = "Jan Jansen",
            Kilometerstand = 50000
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
        var mockRepository = new Mock<IOnderhoudsopdrachtRepository>();
        var mockPublisher = new Mock<IOnderhoudsopdrachtPublisher>();
        var service = new OnderhoudsopdrachtService(mockRepository.Object, mockPublisher.Object, NullLogger<OnderhoudsopdrachtService>.Instance);
        var onderhoudsopdracht = new Onderhoudsopdracht
        {
            AutoId = Guid.NewGuid(),
            Kenteken = "AB-123-CD",
            NaamEigenaar = "Jan Jansen",
            Kilometerstand = 50000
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
        mockRepository.Verify(r => r.UpdateAsync(It.Is<Onderhoudsopdracht>(o => o.MonteurKilometerstand == 50500 && o.Status == OnderhoudsopdrachtStatus.InUitvoering)), Times.Once);

        Assert.NotNull(result);
        Assert.IsType<Response>(result);
        Assert.True(result.Success);
        Assert.Equal("Onderhoudsopdracht gestart voor: " + onderhoudsopdracht.Kenteken, result.Message);
    }

    [Fact]
    public async Task OnderhoudsopdrachtService_OnderhoudsOpdrachtStarten_NullArgument_ShouldThrow()
    {
        // Arrange
        var mockRepository = new Mock<IOnderhoudsopdrachtRepository>();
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
        var mockRepository = new Mock<IOnderhoudsopdrachtRepository>();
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
}