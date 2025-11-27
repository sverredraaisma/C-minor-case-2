using GarageJolusv.AutoAdministratieService.EFMappings;
using GarageJolusv.AutoAdministratieService.Models;
using GarageJolusv.AutoAdministratieService.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace GarageJolusv.AutoAdministratieService.Test.Repositories;

public class LeaseBedrijfRepositoryTests : IDisposable
{
    private readonly DbContextOptions<AutoAdministratieContext> _options;
    private readonly SqliteConnection _connection;

    public LeaseBedrijfRepositoryTests()
    {
        _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();
        
        // These options will be used by the context instances in this test suite, including the connection opened above.
        _options = new DbContextOptionsBuilder<AutoAdministratieContext>()
            .UseSqlite(_connection)
            .Options;

        // Ensure the database is created
        using var context = new AutoAdministratieContext(_options);
        context.Database.EnsureCreated();
    }
    
    public void Dispose()
    {
        _connection.Dispose();
    }
    
    [Fact]
    public void GetAllLeaseBedrijven_ReturnsLeaseBedrijven()
    {
        // Arrange
        var leaseBedrijvenToAdd = new List<LeaseBedrijf>
        {
            new(){
                Id = Guid.NewGuid(),
                Telefoonnummer = "0612345678",
                Adres = "adres",
                Naam = "Test"
            },
            new(){
                Id = Guid.NewGuid(),
                Telefoonnummer = "0612345678",
                Adres = "adres",
                Naam = "Test2"
            }
        };
        using (var context = new AutoAdministratieContext(_options))
        {
            context.LeaseBedrijven.AddRange(leaseBedrijvenToAdd);
            context.SaveChanges();
        }
        using var actContext = new AutoAdministratieContext(_options);
        var repository = new LeaseBedrijfRepository(actContext);
        
        // Act
        var result = repository.GetAllLeaseBedrijven().ToList();
        
        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equivalent(leaseBedrijvenToAdd.Select(lb => lb.Id), result.Select(lb => lb.Id));
    }
    
    [Fact]
    public void GetAutoByKenteken_ReturnsCorrectAuto_WhenKentekenExists()
    {
        // Arrange
        var id = Guid.NewGuid();
        using (var context = new AutoAdministratieContext(_options))
        {
            context.LeaseBedrijven.Add(
                new LeaseBedrijf{
                    Id = id,
                    Telefoonnummer = "0612345678",
                    Adres = "adres",
                    Naam = "Test"
                });
            context.SaveChanges();
        }
        
        using var actContext = new AutoAdministratieContext(_options);
        var repository = new LeaseBedrijfRepository(actContext);
        
        // Act
        var result = repository.GetLeaseBedrijfById(id);
        
        // Assert
        Assert.NotNull(result);
        Assert.Equal(id, result.Id);
    }
    
    [Fact]
    public void GetAutoByKenteken_ReturnsNull_WhenKentekenDoesNotExists()
    {
        // Arrange
        using (var context = new AutoAdministratieContext(_options))
        {
            context.LeaseBedrijven.Add(
                new LeaseBedrijf{
                    Id = Guid.NewGuid(),
                    Telefoonnummer = "0612345678",
                    Adres = "adres",
                    Naam = "Test"
                });
            context.SaveChanges();
        }
        
        using var actContext = new AutoAdministratieContext(_options);
        var repository = new LeaseBedrijfRepository(actContext);
        
        // Act
        var result = repository.GetLeaseBedrijfById(Guid.NewGuid());
        
        // Assert
        Assert.Null(result);
    }
}