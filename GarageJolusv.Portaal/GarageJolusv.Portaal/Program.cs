using GarageJolusv.Portaal.Agents;
using GarageJolusv.Portaal.Components;

var builder = WebApplication.CreateBuilder(args);

var agentUrls = builder.Configuration.GetSection("AgentUrls").Get<Dictionary<string, string>>();
string GetAgentUrl(string agentName)
{
    return Environment.GetEnvironmentVariable(agentName + "Url") ?? 
           agentUrls?[agentName] ?? 
           throw new Exception($"{agentName}Agent Url not found");
}

builder.Services.AddSingleton(new AgentUrl<AutoAdministratieAgent>(GetAgentUrl("AutoAdministratie")));
builder.Services.AddSingleton(new AgentUrl<OnderhoudAgent>(GetAgentUrl("Onderhoud")));
builder.Services.AddScoped<IAutoAdministratieAgent, AutoAdministratieAgent>();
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
return;
