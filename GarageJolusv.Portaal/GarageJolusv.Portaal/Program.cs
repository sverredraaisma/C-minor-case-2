using GarageJolusv.Portaal.Agents;
using GarageJolusv.Portaal.Components;

var builder = WebApplication.CreateBuilder(args);

AgentUrl<AutoAdministratieAgent>.AddUrlToBuilder(builder, "AutoAdministratie");
AgentUrl<LeaseBedrijfAgent>.AddUrlToBuilder(builder, "LeaseBedrijf");
AgentUrl<OnderhoudAgent>.AddUrlToBuilder(builder, "Onderhoud");
builder.Services.AddScoped<IAutoAdministratieAgent, AutoAdministratieAgent>();
builder.Services.AddScoped<ILeaseBedrijfAgent, LeaseBedrijfAgent>();
builder.Services.AddScoped<IOnderhoudAgent, OnderhoudAgent>();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();