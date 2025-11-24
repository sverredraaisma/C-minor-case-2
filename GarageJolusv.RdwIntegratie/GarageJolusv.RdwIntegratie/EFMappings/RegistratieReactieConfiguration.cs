using GarageJolusv.RdwIntegratie.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GarageJolusv.RdwIntegratie.EFMappings;

public class RegistratieReactieConfiguration: IEntityTypeConfiguration<RegistratieReactie>
{
    public void Configure(EntityTypeBuilder<RegistratieReactie> builder)
    {
        builder.HasKey(a => a.Id);
    }
}