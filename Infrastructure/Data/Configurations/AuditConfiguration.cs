using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class AuditConfiguration : IEntityTypeConfiguration<Audit>
{
    public void Configure(EntityTypeBuilder<Audit> builder)
    {
        builder.ToTable("Auditorias");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).HasColumnName("IdAuditoria");

        builder.Property(a => a.UserId).HasColumnName("IdUsuario");
        builder.Property(a => a.AuditActionTypeId).HasColumnName("IdTipoAccionAuditoria").IsRequired();

        builder.Property(a => a.AffectedEntity).HasColumnName("EntidadAfectada").HasMaxLength(100).IsRequired();
        builder.Property(a => a.AffectedRecordId).HasColumnName("IdRegistroAfectado").IsRequired();

        builder.Property(a => a.Timestamp).HasColumnName("FechaHora");
        builder.Property(a => a.Description).HasColumnName("Descripcion").HasMaxLength(500);

        builder.Property(a => a.PreviousValues).HasColumnName("ValoresAnteriores").HasColumnType("JSONB");
        builder.Property(a => a.NewValues).HasColumnName("ValoresNuevos").HasColumnType("JSONB");

        // Para consultar el historial de un registro concreto
        builder.HasIndex(a => new { a.AffectedEntity, a.AffectedRecordId });

        // Relaciones
        builder.HasOne(a => a.User).WithMany().HasForeignKey(a => a.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(a => a.AuditActionType).WithMany().HasForeignKey(a => a.AuditActionTypeId).OnDelete(DeleteBehavior.Restrict);
    }
}
