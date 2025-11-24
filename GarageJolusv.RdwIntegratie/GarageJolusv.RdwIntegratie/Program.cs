using GarageJolusv.RdwIntegratie.EventListeners;
using GarageJolusv.RdwIntegratie.Publishers;
using GarageJolusv.RdwIntegratie.Services;
using Nijntje.Config;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddHttpClient<IRdwConnectionService, RdwConnectionService>();
builder.Services.AddTransient<IXmlParsingService, XmlParsingService>();
builder.Services.AddTransient<IKeuringResultaatPublisher, KeuringResultaatPublisher>();
builder.Services.AddTransient<IOnderhoudAfgerondEventListener, OnderhoudAfgerondEventListener>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


builder.Host.AddNijntje();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();