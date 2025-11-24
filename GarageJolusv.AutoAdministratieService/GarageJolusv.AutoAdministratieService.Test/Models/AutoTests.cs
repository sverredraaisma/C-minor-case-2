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
            NaamEigenaar = "Test",
            Kenteken = "123456"
        };

        // Assert
        Assert.Equal(AutoStatus.InSysteem, auto.Status);
    }
}