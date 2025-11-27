using Nijntje.Config;
using Testcontainers.RabbitMq;

namespace GarageJolusv.AutoAdministratieService.Integration.Test.TestTools;

public class RabbitMqHelper : IDisposable, IAsyncDisposable
{
    private RabbitMqContainer _rabbitMqContainer = null!;
    public INijntjeOptions Options { get; set; } = null!;

    public async Task InitializeAsync()
    {
        _rabbitMqContainer = new RabbitMqBuilder()
            .WithImage("rabbitmq:4.2")
            .WithUsername("guest")
            .WithPassword("guest")
            .Build();

        await _rabbitMqContainer.StartAsync();
        
        Options = new NijntjeOptions
        {
            ExchangeName = "test.exchange",
            QueueName = Guid.NewGuid().ToString(),
            HostName = _rabbitMqContainer.Hostname,
            Port = _rabbitMqContainer.GetMappedPublicPort(),
            UserName = "guest",
            Password = "guest"
        };
    }
    
    public void Dispose()
    {
        _rabbitMqContainer.DisposeAsync().GetAwaiter().GetResult();
    }

    public async ValueTask DisposeAsync()
    {
        await _rabbitMqContainer.DisposeAsync();
    }
}