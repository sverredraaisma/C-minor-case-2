using GarageJolusv.OnderhoudService.Models;
using Microsoft.EntityFrameworkCore;

namespace GarageJolusv.OnderhoudService.EFMappings;

public class OnderhoudDbContext : DbContext
{
    public DbSet<Onderhoudsopdracht> Onderhoudsopdrachten { get; set; }
    public DbSet<Werkzaamheid> Werkzaamheden { get; set; }
    public DbSet<UurtariefWerkzaamheid> UurtariefWerkzaamheden { get; set; }

    public OnderhoudDbContext(DbContextOptions<OnderhoudDbContext> options) : base(options)
    {
        
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new WerkzaamheidConfiguration());
    }
}
