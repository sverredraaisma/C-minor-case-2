using Testcontainers.PostgreSql;

namespace GarageJolusv.AutoAdministratieService.Integration.Test.TestTools;

public class DatabaseHelper : IDisposable, IAsyncDisposable
{
    private PostgreSqlContainer _postgreSqlContainer = null!;

    public async Task InitializeAsync()
    {
        _postgreSqlContainer = new PostgreSqlBuilder()
            .WithImage("postgres:18.1")
            .WithDatabase("AutoAdministratie")
            .WithUsername("postgres")
            .WithPassword("Geheim_101")
            .Build();

        await _postgreSqlContainer.StartAsync();
    }

    public string GetConnectionString()
    {
        return _postgreSqlContainer.GetConnectionString();
    }

    public void Dispose()
    {
        _postgreSqlContainer.DisposeAsync().AsTask().Wait();
    }

    public async ValueTask DisposeAsync()
    {
        await _postgreSqlContainer.DisposeAsync();
    }
}