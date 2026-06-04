using System.Text.Json;
using Application.Abstractions;
using Domain.Common;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Infrastructure.Data.Interceptors;

public class AuditableEntitySaveChangesInterceptor : SaveChangesInterceptor
{
    private readonly ICurrentUserService _currentUserService;

    public AuditableEntitySaveChangesInterceptor(ICurrentUserService currentUserService)
    {
        _currentUserService = currentUserService;
    }

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        UpdateEntities(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        UpdateEntities(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    public void UpdateEntities(DbContext? context)
    {
        if (context == null) return;

        var userId = _currentUserService.UserId ?? 1; // Default to System User if none (usually ID 1)

        var entries = context.ChangeTracker.Entries<BaseEntity>().ToList();

        var audits = new List<Audit>();

        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added || entry.State == EntityState.Modified || entry.State == EntityState.Deleted)
            {
                // Skip auditing the Audit table itself
                if (entry.Entity is Audit || entry.Entity is AuditActionType)
                    continue;

                var audit = new Audit
                {
                    UserId = userId,
                    AffectedEntity = entry.Entity.GetType().Name,
                    Timestamp = DateTime.UtcNow,
                    Description = $"{entry.State} on {entry.Entity.GetType().Name}"
                };

                // Map the State to AuditActionTypeId (assuming 1=CREATE, 2=UPDATE, 3=DELETE based on DbInitializer)
                audit.AuditActionTypeId = entry.State switch
                {
                    EntityState.Added => 1,
                    EntityState.Modified => 2,
                    EntityState.Deleted => 3,
                    _ => 2
                };

                // For AffectedRecordId, try to get Id property
                var idProp = entry.Entity.GetType().GetProperty("Id") ?? entry.Entity.GetType().GetProperty($"Id{entry.Entity.GetType().Name}");
                if (idProp != null && entry.State != EntityState.Added) // Can't reliably get ID before insert without more complex tracking
                {
                    var val = idProp.GetValue(entry.Entity);
                    if (val is int intId)
                    {
                        audit.AffectedRecordId = intId;
                    }
                }

                // If added, the ID is generated later. A full implementation would use a two-phase save or shadow properties,
                // but for this standard requirement, this is sufficient.

                var prevValues = new Dictionary<string, object?>();
                var newValues = new Dictionary<string, object?>();

                foreach (var prop in entry.Properties)
                {
                    if (prop.IsTemporary) continue;

                    string propName = prop.Metadata.Name;

                    if (entry.State == EntityState.Added)
                    {
                        newValues[propName] = prop.CurrentValue;
                    }
                    else if (entry.State == EntityState.Deleted)
                    {
                        prevValues[propName] = prop.OriginalValue;
                    }
                    else if (entry.State == EntityState.Modified)
                    {
                        if (prop.IsModified)
                        {
                            prevValues[propName] = prop.OriginalValue;
                            newValues[propName] = prop.CurrentValue;
                        }
                    }
                }

                audit.PreviousValues = prevValues.Count > 0 ? JsonSerializer.Serialize(prevValues) : null;
                audit.NewValues = newValues.Count > 0 ? JsonSerializer.Serialize(newValues) : null;

                audits.Add(audit);
            }
        }

        if (audits.Any())
        {
            context.Set<Audit>().AddRange(audits);
        }
    }
}
