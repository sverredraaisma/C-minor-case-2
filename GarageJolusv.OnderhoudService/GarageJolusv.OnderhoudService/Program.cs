using GarageJolusv.OnderhoudService.Publishers;
using GarageJolusv.OnderhoudService.Repositories;
using GarageJolusv.OnderhoudService.Services;
using Microsoft.EntityFrameworkCore;
using Nijntje.Config;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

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