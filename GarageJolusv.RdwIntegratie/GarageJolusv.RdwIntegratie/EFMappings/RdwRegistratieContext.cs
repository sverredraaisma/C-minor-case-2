using GarageJolusv.RdwIntegratie.Models;
using Microsoft.EntityFrameworkCore;

namespace GarageJolusv.RdwIntegratie.EFMappings;

public class RdwRegistratieContext(DbContextOptions<RdwRegistratieContext> options): DbContext(options)
{
    public DbSet<Auto> Autos { get; set; }
    public DbSet<RegistratieVerzoek> RegistratieVerzoeken { get; set; }
    public DbSet<RegistratieReactie>  RegistratieReacties { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new AutoConfiguration());
        modelBuilder.ApplyConfiguration(new RegistratieVerzoekConfiguration());
        modelBuilder.ApplyConfiguration(new RegistratieReactieConfiguration());
    }
}