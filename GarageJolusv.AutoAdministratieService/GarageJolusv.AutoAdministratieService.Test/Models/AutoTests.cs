using GarageJolusv.AutoAdministratieService.Models;

namespace GarageJolusv.AutoAdministratieService.Test.Models;

public class AutoTests
{
    [Fact]
    public void AutoStatus_ShouldHaveInSysteemAsDefault()
    {
        // Act
        var auto = new Auto
        {
            Id = Guid.NewGuid(),
            NaamBestuurder = "Test",
            Kenteken = "123456",
            Telefoonnummer = "0612345678",
            Adres = "adres"
        };

        // Assert
        Assert.Equal(AutoStatus.InSysteem, auto.Status);
    }
}