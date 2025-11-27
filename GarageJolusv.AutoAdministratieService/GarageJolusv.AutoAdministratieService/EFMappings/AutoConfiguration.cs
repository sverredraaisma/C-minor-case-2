// Stryker disable all
using GarageJolusv.AutoAdministratieService.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GarageJolusv.AutoAdministratieService.EFMappings;

public class AutoConfiguration : IEntityTypeConfiguration<Auto>
{
    public void Configure(EntityTypeBuilder<Auto> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.NaamBestuurder).IsRequired().HasMaxLength(200);
        builder.Property(a => a.Kenteken).IsRequired().HasMaxLength(20);
        builder.Property(a => a.Telefoonnummer).IsRequired().HasMaxLength(20);
        builder.Property(a => a.Adres).IsRequired().HasMaxLength(200);
        builder.HasOne(a => a.LeaseBedrijf).WithMany(l => l.Autos);
    }
}