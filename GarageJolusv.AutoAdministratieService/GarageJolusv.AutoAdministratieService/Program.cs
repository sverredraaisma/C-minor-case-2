// Stryker disable all
using GarageJolusv.AutoAdministratieService.EFMappings;
using GarageJolusv.AutoAdministratieService.Publishers;
using GarageJolusv.AutoAdministratieService.Repositories;
using GarageJolusv.AutoAdministratieService.Services;
using Microsoft.EntityFrameworkCore;
using Polly;
using Nijntje.Config;

var builder = WebApplication.CreateBuilder(args);

builder.Host.AddNijntje();
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var connectionString =
    Environment.GetEnvironmentVariable("AutoAdministratieDB") ??
    builder.Configuration.GetConnectionString( "AutoAdministratieDB");

builder.Services.AddDbContext<AutoAdministratieContext>(b =>
    b.UseNpgsql(connectionString)
);

builder.Services.AddScoped<IAutoRepository, AutoRepository>();
builder.Services.AddScoped<ILeaseBedrijfRepository, LeaseBedrijfRepository>();
builder.Services.AddScoped<IAutoPublisher, AutoPublisher>();
builder.Services.AddScoped<IOnderhoudsopdrachtPublisher, OnderhoudsopdrachtPublisher>();
builder.Services.AddScoped<IOnderhoudsopdrachtService, OnderhoudsopdrachtService>();

var app = builder.Build();

Policy policy = Policy
    .Handle<Exception>()
    .WaitAndRetry(5, _ => TimeSpan.FromSeconds(3));

policy.Execute(() =>
{
    // Ensure database is created
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<AutoAdministratieContext>();
    context.Database.EnsureCreated();
    LeaseBedrijfSeed.Initialize(context);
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