// Stryker disable all
using GarageJolusv.AutoAdministratieService.Extensions;
using Nijntje.Config;

var builder = WebApplication.CreateBuilder(args);

var connectionString =
    Environment.GetEnvironmentVariable("AutoAdministratieDB") ??
    builder.Configuration.GetConnectionString( "AutoAdministratieDB") ??
    throw new InvalidOperationException("AutoAdministratieDB connection string not found.");

builder.Host.AddNijntje();
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddAutoAdministratieServiceDb(connectionString);
builder.Services.AddAutoAdministratieServiceDependencies();

var app = builder.Build();

app.Services.InitializeAutoAdministratieDb();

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