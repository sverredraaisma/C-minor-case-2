using GarageJolusv.OnderhoudService;
using GarageJolusv.OnderhoudService.Models;
using GarageJolusv.OnderhoudService.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Models;
using GarageJolusv.CommunicationModels.OnderhoudService.Commands;
using GarageJolusv.OnderhoudService.EFMappings;
using Moq;
using Polly;

namespace GarageJolusv.OnderhoudsService.Test.Repositories;

public class OnderhoudRepositoryTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<OnderhoudDbContext> _dbContextOptions;

    public OnderhoudRepositoryTests()
    {
        _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();

        _dbContextOptions = new DbContextOptionsBuilder<OnderhoudDbContext>()
            .UseSqlite(_connection)
            .Options;

        using var context = new OnderhoudDbContext(_dbContextOptions);
        context.Database.EnsureCreated();
    }

    [Fact]
    public async Task OnderhoudsopdrachtRepository_UpdateStatusAsync_ShouldTranslateConcurrencyException()
    {
        // Arrange
        var context = new ThrowingSaveChangesContext(_dbContextOptions);
        var repository = new OnderhoudRepository(context);
        var autoIdToUpdate = Guid.NewGuid();
        var onderhoudsopdracht = new Onderhoudsopdracht
        {
            Id = 1,
            AutoId = autoIdToUpdate,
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
        // save initial entity so it's tracked by the context
        context.Onderhoudsopdrachten.Add(onderhoudsopdracht);
        context.SaveChanges();

        // Act & Assert
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(async () =>
        {
            await repository.UpdateStatusAsync(autoIdToUpdate, OnderhoudsopdrachtStatus.Afgerond);
        });

        Assert.Equal("Status kon niet worden bijgewerkt omdat iemand anders het al heeft veranderd.", ex.Message);
    }

    [Fact]
    public void OnderhoudsopdrachtRepoistory_Create_ShouldCreate()
    {
        // Arrange
        var context = new OnderhoudDbContext(_dbContextOptions);
        var repository = new OnderhoudRepository(context);

        var onderhoudsopdracht = new Onderhoudsopdracht
        {
            Id = 1,
            AutoId = Guid.NewGuid(),
            Kenteken = "ABC123",
            NaamEigenaar = "Jan Jansen",
            Kilometerstand = 150000,
            Telefoonnummer = "0611899135",
            Merk = "Volvo",
            Type = "D10",
            MotorType = "Benzine",
            Onderhoudsomschrijving = "Geen onderhoud"
        };

        // Act
        repository.Create(onderhoudsopdracht);

        // Assert
        var createdOpdracht = context.Onderhoudsopdrachten.Find(1);

        Assert.NotNull(createdOpdracht);
        Assert.Equal(onderhoudsopdracht.AutoId, createdOpdracht.AutoId);
        Assert.Equal(onderhoudsopdracht.Kenteken, createdOpdracht.Kenteken);
        Assert.Equal(onderhoudsopdracht.NaamEigenaar, createdOpdracht.NaamEigenaar);
        Assert.Equal(onderhoudsopdracht.Kilometerstand, createdOpdracht.Kilometerstand);

    }

    [Fact]
    public void OnderhoudsopdrachtRepoistory_GetAll_ShouldReturnList()
    {
        // Arrange
        var context = new OnderhoudDbContext(_dbContextOptions);
        var repository = new OnderhoudRepository(context);
        var expectedOpdrachten = new List<Onderhoudsopdracht>
        {
            new Onderhoudsopdracht
            {
                Id = 1,
                AutoId = Guid.NewGuid(),
                Kenteken = "ABC123",
                NaamEigenaar = "Jan Jansen",
                Kilometerstand = 150000,
                Telefoonnummer = "0611899135",
                Merk = "Volvo",
                Type = "D10",
                MotorType = "Benzine",
                Onderhoudsomschrijving = "Geen onderhoud"
            },
            new Onderhoudsopdracht
            {
                Id = 2,
                AutoId = Guid.NewGuid(),
                Kenteken = "DEF456",
                NaamEigenaar = "Piet Pietersen",
                Kilometerstand = 120000,
                Telefoonnummer = "0611899135",
                Merk = "Volvo",
                Type = "D10",
                MotorType = "Benzine",
                Onderhoudsomschrijving = "Geen onderhoud"
            }
        };
        context.Onderhoudsopdrachten.AddRange(expectedOpdrachten);
        context.SaveChanges();

        // Act
        var result = repository.GetAll();

        // Assert
        Assert.Equal(expectedOpdrachten.Count(), result.Count());
        Assert.All(expectedOpdrachten, eo => result.Any(ro =>
            ro.Id == eo.Id &&
            ro.AutoId == eo.AutoId &&
            ro.Kenteken == eo.Kenteken &&
            ro.NaamEigenaar == eo.NaamEigenaar &&
            ro.Kilometerstand == eo.Kilometerstand));
    }

    [Fact]
    public void OnderhoudsopdrachtRepoistory_GetByAutoId_ShouldReturnCorrectOpdracht()
    {
        // Arrange
        var context = new OnderhoudDbContext(_dbContextOptions);
        var repository = new OnderhoudRepository(context);
        var autoIdToFind = Guid.NewGuid();
        var expectedOpdracht = new Onderhoudsopdracht
        {
            Id = 1,
            AutoId = autoIdToFind,
            Kenteken = "ABC123",
            NaamEigenaar = "Jan Jansen",
            Kilometerstand = 150000,
            Telefoonnummer = "0611899135",
            Merk = "Volvo",
            Type = "D10",
            MotorType = "Benzine",
            Onderhoudsomschrijving = "Geen onderhoud"
        };
        context.Onderhoudsopdrachten.Add(expectedOpdracht);
        context.SaveChanges();

        // Act
        var result = repository.GetByAutoId(autoIdToFind);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedOpdracht.Id, result.Id);
        Assert.Equal(expectedOpdracht.AutoId, result.AutoId);
        Assert.Equal(expectedOpdracht.Kenteken, result.Kenteken);
        Assert.Equal(expectedOpdracht.NaamEigenaar, result.NaamEigenaar);
        Assert.Equal(expectedOpdracht.Kilometerstand, result.Kilometerstand);
    }

    [Fact]
    public void OnderhoudsopdrachtRepoistory_GetByAutoId_ShouldReturnNullIfNotFound()
    {
        // Arrange
        var context = new OnderhoudDbContext(_dbContextOptions);
        var repository = new OnderhoudRepository(context);
        var nonExistentAutoId = Guid.NewGuid();

        // Act
        var result = repository.GetByAutoId(nonExistentAutoId);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task OnderhoudsopdrachtRepository_UpdateStatusAsync_ShouldUpdateStatus()
    {
        // Arrange
        var context = new OnderhoudDbContext(_dbContextOptions);
        var repository = new OnderhoudRepository(context);
        var autoIdToUpdate = Guid.NewGuid();
        var onderhoudsopdracht = new Onderhoudsopdracht
        {
            Id = 1,
            AutoId = autoIdToUpdate,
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
        context.Onderhoudsopdrachten.Add(onderhoudsopdracht);
        context.SaveChanges();

        // Act
        await repository.UpdateStatusAsync(autoIdToUpdate, OnderhoudsopdrachtStatus.Afgerond);

        // Assert
        var updatedOpdracht = context.Onderhoudsopdrachten.First(o => o.AutoId == autoIdToUpdate);
        Assert.Equal(OnderhoudsopdrachtStatus.Afgerond, updatedOpdracht.Status);
    }

    [Fact]
    public async Task OnderhoudsopdrachtRepository_UpdateStatusAsync_ShouldNotThrowIfNotFound()
    {
        // Arrange
        var context = new OnderhoudDbContext(_dbContextOptions);
        var repository = new OnderhoudRepository(context);
        var nonExistentAutoId = Guid.NewGuid();

        // Act & Assert
        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(async () =>
        {
            await repository.UpdateStatusAsync(nonExistentAutoId, OnderhoudsopdrachtStatus.Afgerond);
        });

        Assert.Equal("Onderhoudsopdracht not found for AutoId: " + nonExistentAutoId, exception.Message);
    }

    [Fact]
    public async Task OnderhoudsopdrachtRepository_UpdateAsync_ShouldUpdateOpdracht()
    {
        // Arrange
        var context = new OnderhoudDbContext(_dbContextOptions);
        var repository = new OnderhoudRepository(context);
        var onderhoudsopdracht = new Onderhoudsopdracht
        {
            Id = 1,
            AutoId = Guid.NewGuid(),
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
        context.Onderhoudsopdrachten.Add(onderhoudsopdracht);
        context.SaveChanges();

        // Act
        var toUpdateOnderhoudsopdracht = new Onderhoudsopdracht
        {
            Id = onderhoudsopdracht.Id,
            AutoId = onderhoudsopdracht.AutoId,
            Kenteken = onderhoudsopdracht.Kenteken,
            NaamEigenaar = onderhoudsopdracht.NaamEigenaar,
            Kilometerstand = onderhoudsopdracht.Kilometerstand,
            Status = OnderhoudsopdrachtStatus.Afgerond,
            MonteurKilometerstand = 155000,
            Telefoonnummer = "0611899135",
            Merk = "Volvo",
            Type = "D10",
            MotorType = "Benzine",
            Onderhoudsomschrijving = "Geen onderhoud"
        };
        await repository.UpdateAsync(toUpdateOnderhoudsopdracht);

        // Assert
        var updatedOpdracht = context.Onderhoudsopdrachten.First(o => o.Id == onderhoudsopdracht.Id);
        Assert.Equal((uint)155000, updatedOpdracht.MonteurKilometerstand);
        Assert.Equal(OnderhoudsopdrachtStatus.Afgerond, updatedOpdracht.Status);
    }

    [Fact]
    public async Task OnderhoudsopdrachtRepository_UpdateAsync_ShouldThrowIfNotFound()
    {
        // Arrange
        var context = new OnderhoudDbContext(_dbContextOptions);
        var repository = new OnderhoudRepository(context);
        var nonExistentOpdracht = new Onderhoudsopdracht
        {
            Id = 999,
            AutoId = Guid.NewGuid(),
            Kenteken = "XYZ789",
            NaamEigenaar = "Non Existent",
            Kilometerstand = 50000,
            Telefoonnummer = "0611899135",
            Merk = "Volvo",
            Type = "D10",
            MotorType = "Benzine",
            Onderhoudsomschrijving = "Geen onderhoud"
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(async () =>
        {
            await repository.UpdateAsync(nonExistentOpdracht);
        });
        Assert.Equal("Onderhoudsopdracht not found with Id: " + nonExistentOpdracht.Id, exception.Message);
    }

    private class ThrowingSaveChangesContext : OnderhoudDbContext
    {
        public ThrowingSaveChangesContext(DbContextOptions<OnderhoudDbContext> options) : base(options)
        {
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            throw new DbUpdateConcurrencyException();
        }
    }
    
    [Fact]
    public void WerkzaamheidRepository_GetAllWerkzaamheden_ShouldReturnOrderedList()
    {
        // Arrange
        var context = new OnderhoudDbContext(_dbContextOptions);
        var repository = new OnderhoudRepository(context);

        var werkzaamheden = new List<Werkzaamheid>
        {
            new Werkzaamheid { Id = Guid.NewGuid(), Naam = "B-Reparatie" },
            new Werkzaamheid { Id = Guid.NewGuid(), Naam = "A-Inspectie" }
        };
        context.Werkzaamheden.AddRange(werkzaamheden);
        context.SaveChanges();

        // Act
        var result = repository.GetAllWerkzaamheden().ToList();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("A-Inspectie", result[0].Naam);
        Assert.Equal("B-Reparatie", result[1].Naam);
    }

    [Fact]
    public void OnderhoudsopdrachtRepository_AddWerkzaamheidToOnderhoudsOpdracht_ShouldAddLink()
    {
        // Arrange
        var context = new OnderhoudDbContext(_dbContextOptions);
        var repository = new OnderhoudRepository(context);

        var autoId = Guid.NewGuid();

        var opdracht =  new Onderhoudsopdracht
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

        var werkzaamheid = new Werkzaamheid
        {
            Id = Guid.NewGuid(),
            Naam = "Olie verversen",
            Prijs = 0,
            PerUur = false,
        };

        context.Onderhoudsopdrachten.Add(opdracht);
        context.Werkzaamheden.Add(werkzaamheid);
        context.SaveChanges();

        // Act
        repository.AddWerkzaamheidToOnderhoudsOpdracht(autoId, werkzaamheid.Id);

        // Assert
        var updated = context.Onderhoudsopdrachten.Include(o => o.Werkzaamheden).First(o => o.AutoId == autoId);
        Assert.Single(updated.Werkzaamheden);
        Assert.Equal(werkzaamheid.Id, updated.Werkzaamheden.First().Id);
    }

    [Fact]
    public void OnderhoudsopdrachtRepository_AddUurtariefWerkzaamheid_ShouldCreateAndLinkEntity()
    {
        // Arrange
        var context = new OnderhoudDbContext(_dbContextOptions);
        var repository = new OnderhoudRepository(context);

        var autoId = Guid.NewGuid();

        var opdracht =  new Onderhoudsopdracht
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

        var werkzaamheid = new Werkzaamheid
        {
            Id = Guid.NewGuid(),
            Naam = "Olie verversen",
            Prijs = 0,
            PerUur = false,
        };

        context.Onderhoudsopdrachten.Add(opdracht);
        context.Werkzaamheden.Add(werkzaamheid);
        context.SaveChanges();

        var command = new AddUurtariefWerkzaamheidToOnderhoudsopdracht
        {
            AutoId = autoId,
            WerkzaamheidId = werkzaamheid.Id,
            Beschrijving = "Computertest",
            Uren = 1,
            Minuten = 30
        };

        // Act
        repository.AddUurtariefWerkzaamheidToOnderhoudsOpdracht(command);

        // Assert
        var updated = context.Onderhoudsopdrachten.First(o => o.Id == opdracht.Id);
        Assert.Single(updated.UurtariefWerkzaamheden);

        var uur = updated.UurtariefWerkzaamheden.First();

        Assert.Equal("Computertest", uur.Beschrijving);
        Assert.Equal(1, uur.Uren);
        Assert.Equal(30, uur.Minuten);
        Assert.Equal(werkzaamheid.Id, uur.Werkzaamheid.Id);
    }
    
    [Fact]
    public void AddWerkzaamheidToOnderhoudsOpdracht_ShouldThrow_WhenWerkzaamheidNotFound()
    {
        // Arrange
        var context = new OnderhoudDbContext(_dbContextOptions);
        var repository = new OnderhoudRepository(context);

        var autoId = Guid.NewGuid();

        // Add only an onderhoudsopdracht, NO werkzaamheden
        context.Onderhoudsopdrachten.Add( new Onderhoudsopdracht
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
            });
        context.SaveChanges();

        var nonExistingWerkzaamheidId = Guid.NewGuid();

        // Act + Assert
        var ex = Assert.Throws<Exception>(() =>
            repository.AddWerkzaamheidToOnderhoudsOpdracht(autoId, nonExistingWerkzaamheidId));

        Assert.Equal("Werkzaamheid not found", ex.Message);
    }

    [Fact]
    public void AddUurtariefWerkzaamheidToOnderhoudsOpdracht_ShouldThrow_WhenWerkzaamheidNotFound()
    {
        // Arrange
        var context = new OnderhoudDbContext(_dbContextOptions);
        var repository = new OnderhoudRepository(context);

        var autoId = Guid.NewGuid();

        // Add only an onderhoudsopdracht, NO werkzaamheden
        context.Onderhoudsopdrachten.Add( new Onderhoudsopdracht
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
        });
        context.SaveChanges();

        var command = new AddUurtariefWerkzaamheidToOnderhoudsopdracht
        {
            AutoId = autoId,
            WerkzaamheidId = Guid.NewGuid(), // not in database
            Beschrijving = "Test",
            Uren = 1,
            Minuten = 15
        };

        // Act + Assert
        var ex = Assert.Throws<Exception>(() =>
            repository.AddUurtariefWerkzaamheidToOnderhoudsOpdracht(command));

        Assert.Equal("Werkzaamheid not found", ex.Message);
    }


    public void Dispose()
    {
        _connection.Close();
        _connection.Dispose();
    }
}
