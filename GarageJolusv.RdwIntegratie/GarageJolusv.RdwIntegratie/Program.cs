// Stryker disable all
using GarageJolusv.RdwIntegratie.EFMappings;
using GarageJolusv.RdwIntegratie.EventListeners;
using GarageJolusv.RdwIntegratie.Publishers;
using GarageJolusv.RdwIntegratie.Repositories;
using GarageJolusv.RdwIntegratie.Services;
using Microsoft.EntityFrameworkCore;
using Nijntje.Config;
using Polly;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var connectionString =
    Environment.GetEnvironmentVariable("RdwRegistratieDb") ??
    builder.Configuration.GetConnectionString( "RdwRegistratieDb");

builder.Services.AddDbContext<RdwRegistratieContext>(b =>
    b.UseNpgsql(connectionString)
);

builder.Services.AddHttpClient<IRdwConnectionService, RdwConnectionService>();
builder.Services.AddTransient<IXmlParsingService, XmlParsingService>();
builder.Services.AddTransient<IKeuringResultaatPublisher, KeuringResultaatPublisher>();
builder.Services.AddTransient<IOnderhoudAfgerondEventListener, OnderhoudAfgerondEventListener>();
builder.Services.AddTransient<IFileStorageService, FileStorageService>();
builder.Services.AddTransient<IRegistratieRepository, RegistratieRepository>();

builder.Host.AddNijntje();

var app = builder.Build();
Policy policy = Policy
    .Handle<Exception>()
    .WaitAndRetry(5, _ => TimeSpan.FromSeconds(3));

policy.Execute(() =>
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<RdwRegistratieContext>();
    context.Database.EnsureCreated();
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseHsts();
    
    app.MapOpenApi();
    app.UseSwaggerUI(o =>
    {
        o.SwaggerEndpoint("/openapi/v1.json", "CAS API v1");
        o.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();