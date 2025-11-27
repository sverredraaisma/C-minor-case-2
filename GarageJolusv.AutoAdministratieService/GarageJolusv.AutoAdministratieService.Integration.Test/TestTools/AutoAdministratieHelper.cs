using GarageJolusv.AutoAdministratieService.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Nijntje;
using Nijntje.Config;

namespace GarageJolusv.AutoAdministratieService.Integration.Test.TestTools;

public class AutoAdministratieHelper : IDisposable, IAsyncDisposable
{
    private readonly RabbitMqHelper _rabbitMqHelper = new();
    private readonly DatabaseHelper _databaseHelper = new();
    
    public WebApplicationBuilder Builder { get; } = WebApplication.CreateBuilder();
    public WebApplication App { get; private set; } = null!;
    private Task? runTask = null;

    private void ConnectDatabase(string connectionString)
    {
        Builder.Services.AddAutoAdministratieServiceDb(connectionString);
    }

    public async Task Initialize()
    {
        Builder.Services.AddAutoAdministratieServiceDependencies();
        var rabbitMqHelperTask = _rabbitMqHelper.InitializeAsync();
        var databaseHelperTask = _databaseHelper.InitializeAsync();
        
        await Task.WhenAll(rabbitMqHelperTask, databaseHelperTask);
        
        ConnectDatabase(_databaseHelper.GetConnectionString());
        Builder.Host.AddNijntje(_rabbitMqHelper.Options);
        App = Builder.Build();
        App.Services.InitializeAutoAdministratieDb();
        await App.StartAsync();
    }

    public void Dispose()
    {
        App.StopAsync().Wait();
        App.DisposeAsync().GetAwaiter().GetResult();
        _rabbitMqHelper.Dispose();
        _databaseHelper.Dispose();
    }

    public async ValueTask DisposeAsync()
    {
        await App.StopAsync();
        await App.DisposeAsync();
        await _rabbitMqHelper.DisposeAsync();
        await _databaseHelper.DisposeAsync();
    }
}