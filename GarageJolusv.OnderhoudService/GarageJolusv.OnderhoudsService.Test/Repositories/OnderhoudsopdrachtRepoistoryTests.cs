using GarageJolusv.OnderhoudService.Models;
using GarageJolusv.OnderhoudService.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace GarageJolusv.OnderhoudsService.Test.Repositories;

public class OnderhoudsopdrachtRepoistoryTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<OnderhoudDbContext> _dbContextOptions;

    public OnderhoudsopdrachtRepoistoryTests()
    {
        _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();

        _dbContextOptions = new DbContextOptionsBuilder<OnderhoudDbContext>()
            .UseSqlite(_connection)
            .Options;

        using var context = new OnderhoudDbContext(_dbContextOptions);
        context.Database.EnsureCreated();
    }

    public void Dispose()
    {
        _connection.Close();
        _connection.Dispose();
    }

    [Fact]
    public void OnderhoudsopdrachtRepoistory_Create_ShouldCreate()
    {
        // Arrange
        var context = new OnderhoudDbContext(_dbContextOptions);
        var repository = new OnderhoudsopdrachtRepository(context);

        var onderhoudsopdracht = new Onderhoudsopdracht
        {
            Id = 1,
            AutoId = Guid.NewGuid(),
            Kenteken = "ABC123",
            NaamEigenaar = "Jan Jansen",
            Kilometerstand = 150000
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
        var repository = new OnderhoudsopdrachtRepository(context);
        var expectedOpdrachten = new List<Onderhoudsopdracht>
        {
            new Onderhoudsopdracht
            {
                Id = 1,
                AutoId = Guid.NewGuid(),
                Kenteken = "ABC123",
                NaamEigenaar = "Jan Jansen",
                Kilometerstand = 150000
            },
            new Onderhoudsopdracht
            {
                Id = 2,
                AutoId = Guid.NewGuid(),
                Kenteken = "DEF456",
                NaamEigenaar = "Piet Pietersen",
                Kilometerstand = 120000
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
        var repository = new OnderhoudsopdrachtRepository(context);
        var autoIdToFind = Guid.NewGuid();
        var expectedOpdracht = new Onderhoudsopdracht
        {
            Id = 1,
            AutoId = autoIdToFind,
            Kenteken = "ABC123",
            NaamEigenaar = "Jan Jansen",
            Kilometerstand = 150000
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
        var repository = new OnderhoudsopdrachtRepository(context);
        var nonExistentAutoId = Guid.NewGuid();
        // Act
        var result = repository.GetByAutoId(nonExistentAutoId);
        // Assert
        Assert.Null(result);
    }
}
