using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using GarageJolusv.AutoAdministratieService.EFMappings;
using GarageJolusv.AutoAdministratieService.Models;
using GarageJolusv.AutoAdministratieService.Repositories;

namespace GarageJolusv.AutoAdministratieService.Test.Repositories;

public class AutoRepositoryTests : IDisposable
{
    private readonly DbContextOptions<AutoAdministratieContext> _options;
    private readonly SqliteConnection _connection;

    public AutoRepositoryTests()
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
    public void GetAutosOpTerrein_ReturnsAutosWithStatusNotInSysteem()
    {
        // Arrange
        using (var context = new AutoAdministratieContext(_options))
        {
            context.Autos.Add(
                new Auto
                {
                    Id = Guid.NewGuid(),
                    Kenteken = "123",
                    NaamBestuurder = "Luuk",
                    Status = AutoStatus.InSysteem,
                    Telefoonnummer = "0612345678",
                    Adres = "adres"
                });
            
            context.Autos.Add(
                new Auto
                {
                    Id = Guid.NewGuid(),
                    Kenteken = "124",
                    NaamBestuurder = "Sverre",
                    Status = AutoStatus.Aangemeld,
                    Telefoonnummer = "0612345678",
                    Adres = "adres"
                });
            
            context.SaveChanges();
        }
        using var actContext = new AutoAdministratieContext(_options);
        var repository = new AutoRepository(actContext);
        
        // Act
        var result = repository.GetAutosOpTerrein().ToList();
        
        // Assert
        Assert.Single(result);
        Assert.Collection(result, a => Assert.Equal("124", a.Kenteken));
    }
    
    [Fact]
    public void GetAutoByKenteken_ReturnsCorrectAuto_WhenKentekenExists()
    {
        // Arrange
        using (var context = new AutoAdministratieContext(_options))
        {
            context.Autos.Add(
                new Auto
                {
                    Id = Guid.NewGuid(),
                    Kenteken = "123",
                    NaamBestuurder = "Luuk",
                    Status = AutoStatus.InSysteem,
                    Telefoonnummer = "0612345678",
                    Adres = "adres"
                });
            context.SaveChanges();
        }
        
        using var actContext = new AutoAdministratieContext(_options);
        var repository = new AutoRepository(actContext);
        
        // Act
        var result = repository.GetAutoByKenteken("123");
        
        // Assert
        Assert.NotNull(result);
        Assert.Equal("123", result.Kenteken);
    }
    
    [Fact]
    public void GetAutoByKenteken_ReturnsNull_WhenKentekenDoesNotExists()
    {
        // Arrange
        using (var context = new AutoAdministratieContext(_options))
        {
            context.Autos.Add(
                new Auto
                {
                    Id = Guid.NewGuid(),
                    Kenteken = "123",
                    NaamBestuurder = "Luuk",
                    Status = AutoStatus.InSysteem,
                    Telefoonnummer = "0612345678",
                    Adres = "adres"
                });
            context.SaveChanges();
        }
        
        using var actContext = new AutoAdministratieContext(_options);
        var repository = new AutoRepository(actContext);
        
        // Act
        var result = repository.GetAutoByKenteken("124");
        
        // Assert
        Assert.Null(result);
    }
    
    [Fact]
    public void GetAuto_ReturnsCorrectAuto_WhenIdExists()
    {
        // Arrange
        var id = Guid.NewGuid();
        using (var context = new AutoAdministratieContext(_options))
        {
            context.Autos.Add(
                new Auto
                {
                    Id = id,
                    Kenteken = "123",
                    NaamBestuurder = "Luuk",
                    Status = AutoStatus.InSysteem,
                    Telefoonnummer = "0612345678",
                    Adres = "adres"
                });
            context.SaveChanges();
        }
        
        using var actContext = new AutoAdministratieContext(_options);
        var repository = new AutoRepository(actContext);
        
        // Act
        var result = repository.GetAuto(id);
        
        // Assert
        Assert.NotNull(result);
        Assert.Equal(id, result.Id);
    }
    
    [Fact]
    public void GetAuto_ReturnsNull_WhenIdDoesNotExists()
    {
        // Arrange
        using (var context = new AutoAdministratieContext(_options))
        {
            context.Autos.Add(
                new Auto
                {
                    Id = Guid.NewGuid(),
                    Kenteken = "123",
                    NaamBestuurder = "Luuk",
                    Status = AutoStatus.InSysteem,
                    Telefoonnummer = "0612345678",
                    Adres = "adres"
                });
            context.SaveChanges();
        }
        
        using var actContext = new AutoAdministratieContext(_options);
        var repository = new AutoRepository(actContext);
        
        // Act
        var result = repository.GetAuto(Guid.Empty);
        
        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void AddAuto_ShouldAddAuto()
    {
        // Arrange
        using var actContext = new AutoAdministratieContext(_options);
        var repository = new AutoRepository(actContext);
        var id = Guid.NewGuid();
        
        // Act
        repository.AddAuto(new Auto
        {
            Id = id,
            Kenteken = "123",
            NaamBestuurder = "Luuk",
            Status = AutoStatus.InSysteem,
            Telefoonnummer = "0612345678",
            Adres = "adres"
        });
        
        // Assert
        using var assertContext = new AutoAdministratieContext(_options);
        Assert.Single(assertContext.Autos);
        Assert.Equal("123", assertContext.Autos.First().Kenteken);
        Assert.Equal(AutoStatus.InSysteem, assertContext.Autos.First().Status);
        Assert.Equal(id, assertContext.Autos.First().Id);
        Assert.Equal("Luuk", assertContext.Autos.First().NaamBestuurder);
    }
    
    [Fact]
    public void UpdateAutoStatus_ShouldUpdateStatus_WhenAutoExists()
    {
        // Arrange
        var id = Guid.NewGuid();
        using (var context = new AutoAdministratieContext(_options))
        {
            context.Autos.Add(
                new Auto
                {
                    Id = id,
                    Kenteken = "123",
                    NaamBestuurder = "Luuk",
                    Status = AutoStatus.InSysteem,
                    Telefoonnummer = "0612345678",
                    Adres = "adres"
                });
            context.SaveChanges();
        }
        
        using var actContext = new AutoAdministratieContext(_options);
        var repository = new AutoRepository(actContext);
        
        // Act
        repository.UpdateAutoStatus(id, AutoStatus.Aangemeld);
        
        // Assert
        using var assertContext = new AutoAdministratieContext(_options);
        Assert.Single(assertContext.Autos);
        Assert.Equal(AutoStatus.Aangemeld, assertContext.Autos.First().Status);
    }
    
    [Fact]
    public void UpdateAutoStatus_ShouldDoNothing_WhenAutoDoesNotExists()
    {
        // Arrange
        using (var context = new AutoAdministratieContext(_options))
        {
            context.Autos.Add(
                new Auto
                {
                    Id = Guid.NewGuid(),
                    Kenteken = "123",
                    NaamBestuurder = "Luuk",
                    Status = AutoStatus.InSysteem,
                    Telefoonnummer = "0612345678",
                    Adres = "adres"
                });
            context.SaveChanges();
        }
        
        using var actContext = new AutoAdministratieContext(_options);
        var repository = new AutoRepository(actContext);
        
        // Act
        repository.UpdateAutoStatus(Guid.Empty, AutoStatus.Aangemeld);
        
        // Assert
        using var assertContext = new AutoAdministratieContext(_options);
        Assert.Single(assertContext.Autos);
        Assert.Equal(AutoStatus.InSysteem, assertContext.Autos.First().Status);
    }
}