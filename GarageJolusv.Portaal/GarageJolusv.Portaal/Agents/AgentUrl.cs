namespace GarageJolusv.Portaal.Agents;

public record AgentUrl<T>(
    string Url)
{
    public static void AddUrlToBuilder(WebApplicationBuilder builder, string agentName)
    {
        var agentUrls = builder.Configuration.GetSection("AgentUrls").Get<Dictionary<string, string>>();
        var setUrl =  Environment.GetEnvironmentVariable(agentName + "Url") ?? 
               agentUrls?[agentName] ?? 
               throw new Exception($"{agentName}Agent Url not found");

        builder.Services.AddSingleton(new AgentUrl<T>(setUrl));
    }
}