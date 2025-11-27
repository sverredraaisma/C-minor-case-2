using System.Diagnostics.CodeAnalysis;
using GarageJolusv.AutoAdministratieService.EFMappings;
using Polly;

namespace GarageJolusv.AutoAdministratieService.Extensions;

[ExcludeFromCodeCoverage]
public static class ServiceProviderExtensions
{
    public static void InitializeAutoAdministratieDb(this IServiceProvider serviceProvider)
    {
        Policy policy = Policy
            .Handle<Exception>()
            .WaitAndRetry(5, _ => TimeSpan.FromSeconds(3));

        policy.Execute(() =>
        {
            // Ensure database is created
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AutoAdministratieContext>();
            context.Database.EnsureCreated();
            LeaseBedrijfSeed.Initialize(context);
        });
    }
}