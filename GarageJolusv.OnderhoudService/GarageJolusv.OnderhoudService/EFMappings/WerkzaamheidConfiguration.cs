// Stryker disable all
using GarageJolusv.OnderhoudService.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GarageJolusv.OnderhoudService.EFMappings;

public class WerkzaamheidConfiguration: IEntityTypeConfiguration<Werkzaamheid>
{
    public void Configure(EntityTypeBuilder<Werkzaamheid> builder)
    {
        builder.HasKey(a => a.Id);
    }
}