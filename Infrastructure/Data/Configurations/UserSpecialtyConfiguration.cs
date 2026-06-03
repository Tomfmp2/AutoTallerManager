using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class UserSpecialtyConfiguration : IEntityTypeConfiguration<UserSpecialty>
{
    public void Configure(EntityTypeBuilder<UserSpecialty> builder)
    {
        builder.ToTable("UsuarioCargos");
        builder.HasKey(x => new { x.UserId, x.MechanicSpecialtyId });

        builder.HasOne(x => x.User)
            .WithMany(u => u.UserSpecialties)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.MechanicSpecialty)
            .WithMany(ms => ms.UserSpecialties)
            .HasForeignKey(x => x.MechanicSpecialtyId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
