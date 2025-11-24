using GarageJolusv.OnderhoudService.Models;
using Microsoft.EntityFrameworkCore;

namespace GarageJolusv.OnderhoudService.Repositories;

public class OnderhoudDbContext : DbContext
{
    public DbSet<Onderhoudsopdracht> Onderhoudsopdrachten { get; set; }

    public OnderhoudDbContext(DbContextOptions<OnderhoudDbContext> options) : base(options)
    {
    }
}
