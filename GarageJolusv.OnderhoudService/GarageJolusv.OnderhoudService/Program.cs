// Stryker disable all
using GarageJolusv.OnderhoudService.Publishers;
using GarageJolusv.OnderhoudService.Repositories;
using GarageJolusv.OnderhoudService.Services;
using Microsoft.EntityFrameworkCore;
using Nijntje.Config;
using System.Text.Json.Serialization;
using Polly;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers().AddJsonOptions(x =>
{
    x.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

builder.Services.AddTransient<IOnderhoudsopdrachtService, OnderhoudsopdrachtService>();
builder.Services.AddTransient<IOnderhoudsopdrachtRepository, OnderhoudsopdrachtRepository>();
builder.Services.AddTransient<IOnderhoudsopdrachtPublisher, OnderhoudsopdrachtPublisher>();

var connectionString =
    Environment.GetEnvironmentVariable("OnderhoudDb")
    ?? builder.Configuration.GetConnectionString("OnderhoudDb");

builder.Services.AddDbContext<OnderhoudDbContext>(options =>
    options.UseNpgsql(connectionString)
);

builder.Host.AddNijntje();

var app = builder.Build();

Policy policy = Policy
    .Handle<Exception>()
    .WaitAndRetry(5, _ => TimeSpan.FromSeconds(3));

policy.Execute(() =>
{
    // Ensure database is created
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<OnderhoudDbContext>();
    context.Database.EnsureCreated();
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();