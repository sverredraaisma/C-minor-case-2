// Stryker disable all
using GarageJolusv.AutoAdministratieService.Models;
using Microsoft.EntityFrameworkCore;

namespace GarageJolusv.AutoAdministratieService.EFMappings;

public class AutoAdministratieContext(DbContextOptions<AutoAdministratieContext> options) : DbContext(options)
{
    public DbSet<Auto> Autos { get; set; }
    public DbSet<LeaseBedrijf> LeaseBedrijven { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new AutoConfiguration());
        modelBuilder.ApplyConfiguration(new LeaseBedrijfConfiguration());
    }
}