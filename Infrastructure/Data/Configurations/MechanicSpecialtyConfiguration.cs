using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class MechanicSpecialtyConfiguration : IEntityTypeConfiguration<MechanicSpecialty>
{
    public void Configure(EntityTypeBuilder<MechanicSpecialty> builder)
    {
        builder.ToTable("CargosMecanico");
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(x => x.Description)
            .HasMaxLength(500);

        builder.HasIndex(x => x.Name).IsUnique();
        
        builder.Property(x => x.IsActive).HasDefaultValue(true);
    }
}
