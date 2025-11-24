using GarageJolusv.OnderhoudService.Models;

namespace GarageJolusv.OnderhoudsService.Test.Models;

public class OnderhoudopdrachtTests
{
    [Fact]
    public void Onderhoudsopdracht_ShouldInitialize_WithValidProperties()
    {
        // Arrange
        var autoId = Guid.NewGuid();
        var kenteken = "AB-123-CD";
        var eigenaarNaam = "Jan Jansen";
        uint kilometerteller = 50000;

        // Act
        var opdracht = new Onderhoudsopdracht
        {
            AutoId = autoId,
            Kenteken = kenteken,
            NaamEigenaar = eigenaarNaam,
            Kilometerstand = kilometerteller
        };

        // Assert
        Assert.Equal(autoId, opdracht.AutoId);
        Assert.Equal(kenteken, opdracht.Kenteken);
        Assert.Equal(eigenaarNaam, opdracht.NaamEigenaar);
        Assert.Equal(kilometerteller, opdracht.Kilometerstand);
    }
}