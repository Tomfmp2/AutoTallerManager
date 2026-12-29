using System.Text.Json;
using Domain.Common;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Infrastructure.Data.Context;

/// <summary>Un cambio que hay que registrar. El id de las filas nuevas solo se conoce después de guardarlas.</summary>
internal sealed record PendingAudit(BaseEntity Entity, string Action, string? Before, string? After);

internal static class AuditTrail
{
    public const string Created = "CREATE";
    public const string Updated = "UPDATE";
    public const string Deleted = "DELETE";

    // Las notificaciones son avisos derivados de un cambio que ya queda registrado.
    private static readonly HashSet<Type> IgnoredEntities = [typeof(Audit), typeof(AuditActionType), typeof(Notification)];

    // Ni secretos, ni archivos, ni lo que cambia solo por entrar: el historial lo leen personas.
    private static readonly HashSet<string> IgnoredProperties =
    [
        nameof(User.PasswordHash), nameof(User.RefreshToken), nameof(User.RefreshTokenExpiryTime),
        nameof(User.LastLoginDate), nameof(User.LastModifiedAt), nameof(User.CreatedAt), nameof(VehiclePhoto.PhotoData)
    ];

    public static List<PendingAudit> Capture(ChangeTracker tracker)
    {
        var pending = new List<PendingAudit>();
        foreach (var entry in tracker.Entries<BaseEntity>())
        {
            if (IgnoredEntities.Contains(entry.Entity.GetType()))
                continue;

            switch (entry.State)
            {
                case EntityState.Added:
                    pending.Add(new PendingAudit(entry.Entity, Created, null, Serialize(Visible(entry), p => p.CurrentValue)));
                    break;
                case EntityState.Deleted:
                    pending.Add(new PendingAudit(entry.Entity, Deleted, Serialize(Visible(entry), p => p.OriginalValue), null));
                    break;
                case EntityState.Modified:
                    var changed = Visible(entry).Where(p => p.IsModified && !Equals(p.OriginalValue, p.CurrentValue)).ToList();
                    if (changed.Count > 0)
                        pending.Add(new PendingAudit(entry.Entity, Updated,
                            Serialize(changed, p => p.OriginalValue), Serialize(changed, p => p.CurrentValue)));
                    break;
            }
        }
        return pending;
    }

    private static IEnumerable<PropertyEntry> Visible(EntityEntry entry) =>
        entry.Properties.Where(p => !p.IsTemporary && !p.Metadata.IsConcurrencyToken && !IgnoredProperties.Contains(p.Metadata.Name));

    private static string Serialize(IEnumerable<PropertyEntry> properties, Func<PropertyEntry, object?> value) =>
        JsonSerializer.Serialize(properties.ToDictionary(p => p.Metadata.Name, value));
}
