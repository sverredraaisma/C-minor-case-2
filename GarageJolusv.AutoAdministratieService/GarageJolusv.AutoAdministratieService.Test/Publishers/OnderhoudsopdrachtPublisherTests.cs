using GarageJolusv.AutoAdministratieService.Models;
using GarageJolusv.AutoAdministratieService.Publishers;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Events;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Models;
using Moq;
using Nijntje.EventRouting;
using Auto = GarageJolusv.AutoAdministratieService.Models.Auto;
using LeaseBedrijf = GarageJolusv.AutoAdministratieService.Models.LeaseBedrijf;

namespace GarageJolusv.AutoAdministratieService.Test.Publishers;

public class OnderhoudsopdrachtPublisherTests
{
    [Fact]
    public async Task PublishOnderhoudsopdrachtSubmitted_ShouldPublishEventWithCorrectBody()
    {
        // Arrange
        var auto = new Auto
        {
            Id = Guid.Empty,
            Kenteken = "123456789",
            NaamBestuurder = "Luuk Schoon",
            Telefoonnummer = "0612345678",
            Adres = "adres"
        };
        var opdracht = new Onderhoudsopdracht
        {
            Kilometerstand = 123,
            IsApkKeuring = false,
            Merk = "Honda",
            MotorType = MotorTypes.Benzine,
            Onderhoudsomschrijving = "Test opdracht.",
            Type = "cb500x"
        };
        var publisherMock = new Mock<INijntjePublisher>();

        var sut = new OnderhoudsopdrachtPublisher(publisherMock.Object);
        
        // Act
        await sut.PublishOnderhoudsopdrachtSubmitted(auto, opdracht);
        
        // Assert
        publisherMock.Verify(
            m => m.PublishAsync(
                It.IsAny<string>(),
                It.Is<OnderhoudsopdrachtSubmitted>(oos =>
                    oos.Kenteken == "123456789" &&
                    oos.AutoId == Guid.Empty &&
                    oos.NaamEigenaar == "Luuk Schoon" &&
                    oos.Kilometerstand == 123
                )
            ), Times.Once);
    }
    
    [Fact]
    public async Task PublishOnderhoudsopdrachtSubmitted_ShouldPublishEventWithLeaseBedrijfData_WhenLeaseBedrijfSet()
    {
        // Arrange
        var auto = new Auto
        {
            Id = Guid.Empty,
            Kenteken = "123456789",
            NaamBestuurder = "Luuk Schoon",
            Telefoonnummer = "0612345678",
            Adres = "adres",
            LeaseBedrijf = new LeaseBedrijf { Naam = "Lease bedrijf", Telefoonnummer = "0687654321", Adres = "Adres"}
        };
        var opdracht = new Onderhoudsopdracht
        {
            Kilometerstand = 123,
            IsApkKeuring = false,
            Merk = "Honda",
            MotorType = MotorTypes.Benzine,
            Onderhoudsomschrijving = "Test opdracht.",
            Type = "cb500x"
        };
        var publisherMock = new Mock<INijntjePublisher>();

        var sut = new OnderhoudsopdrachtPublisher(publisherMock.Object);
        
        // Act
        await sut.PublishOnderhoudsopdrachtSubmitted(auto, opdracht);
        
        // Assert
        publisherMock.Verify(
            m => m.PublishAsync(
                It.IsAny<string>(),
                It.Is<OnderhoudsopdrachtSubmitted>(oos =>
                    oos.Telefoonnummer == "0687654321" &&
                    oos.NaamEigenaar == "Lease bedrijf"
                )
            ), Times.Once);
    }
    
    [Fact]
    public async Task PublishOnderhoudsopdrachtSubmitted_ShouldPublishEventWithCorrectTopic()
    {
        // Arrange
        var auto = new Auto
        {
            Kenteken = "123456789",
            NaamBestuurder = "Luuk Schoon",
            Telefoonnummer = "0612345678",
            Adres = "adres"
        };
        var opdracht = new Onderhoudsopdracht
        {
            Kilometerstand = 123,
            IsApkKeuring = false,
            Merk = "Honda",
            MotorType = MotorTypes.Benzine,
            Onderhoudsomschrijving = "Test opdracht.",
            Type = "cb500x"
        };
        var publisherMock = new Mock<INijntjePublisher>();

        var sut = new OnderhoudsopdrachtPublisher(publisherMock.Object);
        
        // Act
        await sut.PublishOnderhoudsopdrachtSubmitted(auto, opdracht);
        
        // Assert
        publisherMock.Verify(
            m => m.PublishAsync(
                "GarageJolusv.AutoAdministratieService.OnderhoudsopdrachtSubmitted",
                It.IsAny<OnderhoudsopdrachtSubmitted>()
            ), Times.Once);
    }
}