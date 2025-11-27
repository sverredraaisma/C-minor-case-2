// Stryker disable all
using GarageJolusv.AutoAdministratieService.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GarageJolusv.AutoAdministratieService.EFMappings;

public class LeaseBedrijfConfiguration : IEntityTypeConfiguration<LeaseBedrijf>
{
    public void Configure(EntityTypeBuilder<LeaseBedrijf> builder)
    {
        builder.HasKey(lb => lb.Id);
        builder.Property(lb => lb.Naam).IsRequired().HasMaxLength(100);
        builder.Property(lb => lb.Telefoonnummer).IsRequired().HasMaxLength(20);
        builder.Property(lb => lb.Adres).IsRequired().HasMaxLength(200);
        builder.HasMany(lb => lb.Autos).WithOne(a => a.LeaseBedrijf);
    }
}