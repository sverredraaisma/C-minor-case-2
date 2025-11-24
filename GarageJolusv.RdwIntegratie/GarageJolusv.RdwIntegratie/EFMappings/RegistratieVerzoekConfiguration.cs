using GarageJolusv.RdwIntegratie.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GarageJolusv.RdwIntegratie.EFMappings;

public class RegistratieVerzoekConfiguration: IEntityTypeConfiguration<RegistratieVerzoek>
{
    public void Configure(EntityTypeBuilder<RegistratieVerzoek> builder)
    {
        builder.HasKey(a => a.Id);
    }
}