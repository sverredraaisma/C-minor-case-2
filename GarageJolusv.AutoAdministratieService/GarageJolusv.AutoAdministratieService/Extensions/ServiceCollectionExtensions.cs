using System.Diagnostics.CodeAnalysis;
using GarageJolusv.AutoAdministratieService.EFMappings;
using GarageJolusv.AutoAdministratieService.Publishers;
using GarageJolusv.AutoAdministratieService.Repositories;
using GarageJolusv.AutoAdministratieService.Services;
using Microsoft.EntityFrameworkCore;

namespace GarageJolusv.AutoAdministratieService.Extensions;

[ExcludeFromCodeCoverage]
public static class ServiceCollectionExtensions
{
    public static void AddAutoAdministratieServiceDependencies(this IServiceCollection services)
    {
        services.AddScoped<IAutoRepository, AutoRepository>();
        services.AddScoped<ILeaseBedrijfRepository, LeaseBedrijfRepository>();
        services.AddScoped<IAutoPublisher, AutoPublisher>();
        services.AddScoped<IOnderhoudsopdrachtPublisher, OnderhoudsopdrachtPublisher>();
        services.AddScoped<IOnderhoudsopdrachtService, OnderhoudsopdrachtService>();
    }
    
    public static void AddAutoAdministratieServiceDb(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AutoAdministratieContext>(b =>
            b.UseNpgsql(connectionString)
        );
    }
}