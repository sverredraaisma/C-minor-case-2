using GarageJolusv.AutoAdministratieService.Models;

namespace GarageJolusv.AutoAdministratieService.Test.Models;

public class LeaseBedrijfTests
{
    [Fact]
    public void LeaseBedrijf_ShouldHaveEmptyCollectionOfAutos()
    {
        // Arrange
        var leaseBedrijf = new LeaseBedrijf
        {
            Naam = "Test",
            Adres = "adres",
            Telefoonnummer = "0612345678"
        };
        
        // Act
        var result = leaseBedrijf.Autos;
        
        // Assert
        Assert.Empty(result);
        Assert.IsAssignableFrom<ICollection<Auto>>(result);
    }
}