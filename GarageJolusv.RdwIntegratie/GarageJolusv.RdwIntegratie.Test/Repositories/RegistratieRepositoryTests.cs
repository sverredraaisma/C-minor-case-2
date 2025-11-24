using GarageJolusv.CommunicationModels.OnderhoudService.Events;
using GarageJolusv.RdwIntegratie.EFMappings;
using GarageJolusv.RdwIntegratie.Models;
using GarageJolusv.RdwIntegratie.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace GarageJolusv.RdwIntegratie.Test.Repositories;

public class RegistratieRepositoryTests
{
    private RdwRegistratieContext CreateContext()
    {
        var connection = new SqliteConnection("Filename=:memory:");
        connection.Open();

        // These options will be used by the context instances in this test suite, including the connection opened above.
        var options = new DbContextOptionsBuilder<RdwRegistratieContext>()
            .UseSqlite(connection)
            .Options;

        // Ensure the database is created
        using var context = new RdwRegistratieContext(options);
        context.Database.EnsureCreated();
        return new RdwRegistratieContext(options);
    }
    
    [Fact]
    public void GetAuto_ShouldCreateNewAuto_WhenNotExists()
    {
        // Arrange
        var ctx = CreateContext();
        var repo = new RegistratieRepository(ctx);

        var onderhoudsOpdrachtEvent = new OnderhoudsopdrachtAfgerond(Guid.NewGuid())
        {
            AutoId = Guid.NewGuid(),
            Kenteken = "13-BS-RD",
            NaamEigenaar = "Arend Dnera",
            Kilometerstand = 12000,
            Keuringsdatum = DateTime.ParseExact("21-10-2025", "dd-MM-yyyy", null)
        };

        // Act
        Auto auto = repo.GetAuto(onderhoudsOpdrachtEvent);

        // Assert
        Assert.NotNull(auto);
        Assert.Equal(onderhoudsOpdrachtEvent.AutoId, auto.Id);
        Assert.Equal("Arend Dnera", auto.NaamEigenaar);
        Assert.Equal("13-BS-RD", auto.Kenteken);

        Assert.True(ctx.Autos.Any(a => a.Id == onderhoudsOpdrachtEvent.AutoId));
    }
    
    [Fact]
    public void GetAuto_ShouldReturnExisting_WhenAlreadyExists()
    {
        // Arrange
        var ctx = CreateContext();

        var existingAuto = new Auto
        {
            Id = Guid.NewGuid(),
            NaamEigenaar = "Arend Dnera",
            Kenteken = "13-BS-RD"
        };
        ctx.Autos.Add(existingAuto);
        ctx.SaveChanges();

        var repo = new RegistratieRepository(ctx);

        var onderhoudsOpdrachtEvent = new OnderhoudsopdrachtAfgerond(Guid.NewGuid())
        {
            AutoId = existingAuto.Id,
            Kenteken = "13-BS-RD",
            NaamEigenaar = "Arend Dnera",
            Kilometerstand = 12000,
            Keuringsdatum = DateTime.ParseExact("21-10-2025", "dd-MM-yyyy", null)
        };

        // Act
        Auto auto = repo.GetAuto(onderhoudsOpdrachtEvent);

        // Assert
        Assert.Equal(existingAuto.Id, auto.Id);
        Assert.Equal("Arend Dnera", auto.NaamEigenaar);
        Assert.Equal("13-BS-RD", auto.Kenteken); // unchanged
    }
    
    [Fact]
    public void SaveRegistratieVerzoek_ShouldPersist()
    {
        // Arrange
        var ctx = CreateContext();
        var existingAuto = new Auto
        {
            Id = Guid.NewGuid(),
            NaamEigenaar = "Arend Dnera",
            Kenteken = "13-BS-RD"
        };
        ctx.Autos.Add(existingAuto);
        ctx.SaveChanges();

        var repo = new RegistratieRepository(ctx);

        var verzoek = new RegistratieVerzoek
        {
            Id = Guid.NewGuid(),
            Auto = existingAuto,
            FilePath = "test.xml",
            RegistratieDatum = DateTime.UtcNow
        };

        // Act
        repo.SaveRegistratieVerzoek(verzoek);

        // Assert
        var loaded = ctx.RegistratieVerzoeken.FirstOrDefault(v => v.Id == verzoek.Id);
        Assert.NotNull(loaded);
        Assert.Equal("test.xml", loaded!.FilePath);
    }
    [Fact]
    public void SaveRegistratieReactie_ShouldPersist()
    {
        // Arrange
        var ctx = CreateContext();
        var existingAuto = new Auto
        {
            Id = Guid.NewGuid(),
            NaamEigenaar = "Arend Dnera",
            Kenteken = "13-BS-RD"
        };
        
        var existingVerzoek = new RegistratieVerzoek
        {
            Id = Guid.NewGuid(),
            Auto = existingAuto,
            FilePath = "test.xml",
            RegistratieDatum = DateTime.UtcNow
        };
        ctx.Autos.Add(existingAuto);
        ctx.RegistratieVerzoeken.Add(existingVerzoek);
        ctx.SaveChanges();
        
        var repo = new RegistratieRepository(ctx);
        var reactie = new RegistratieReactie
        {
            Id = Guid.NewGuid(),
            Auto = existingAuto,
            RegistratieVerzoek = existingVerzoek,
            FilePath = "response.xml",
            Resultaat = true
        };

        // Act
        repo.SaveRegistratieReactie(reactie);

        // Assert
        var loaded = ctx.RegistratieReacties.FirstOrDefault(r => r.Id == reactie.Id);
        Assert.NotNull(loaded);
        Assert.True(loaded!.Resultaat);
        Assert.Equal("response.xml", loaded.FilePath);
    }

    [Fact]
    public void GetVerzoek_ShouldReturnPersistedEntry()
    {
        // Arrange
        var ctx = CreateContext();
        var existingAuto = new Auto
        {
            Id = Guid.NewGuid(),
            NaamEigenaar = "Arend Dnera",
            Kenteken = "13-BS-RD"
        };
        
        var existingVerzoek = new RegistratieVerzoek
        {
            Id = Guid.NewGuid(),
            Auto = existingAuto,
            FilePath = "test.xml",
            RegistratieDatum = DateTime.UtcNow
        };
        ctx.Autos.Add(existingAuto);
        ctx.RegistratieVerzoeken.Add(existingVerzoek);
        ctx.SaveChanges();
        
        var repo = new RegistratieRepository(ctx);

        // Act
        var result = repo.GetVerzoek(existingVerzoek.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("test.xml", result.FilePath);
    }
}
