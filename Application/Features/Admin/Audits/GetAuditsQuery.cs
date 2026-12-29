using System.Text.Json;
using Application.Abstractions;
using Application.Common;
using Domain.Constants;
using Domain.Entities;
using Domain.Rules;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Admin.Audits;

/// <param name="Usuario">Es null cuando el cambio no lo hizo nadie con sesión.</param>
public record AuditDto(
    int Id, DateTime Fecha, string? Usuario, string Accion, string Entidad, int RegistroId, List<FieldChangeDto> Campos);

/// <param name="Antes">Es null si el campo estaba vacío o si el registro se creó en ese momento.</param>
public record FieldChangeDto(string Campo, string? Antes, string? Despues);

/// <summary>Quién cambió qué, cuándo y qué decía antes.</summary>
public class GetAuditsQuery : PagedQuery, IRequest<Result<PagedResult<AuditDto>>>
{
    /// <summary>Nombre interno de la entidad, por ejemplo ServiceOrder.</summary>
    public string? Entidad { get; set; }
    public int? RegistroId { get; set; }
}

public class GetAuditsQueryHandler : IRequestHandler<GetAuditsQuery, Result<PagedResult<AuditDto>>>
{
    private readonly IApplicationDbContext _db;

    public GetAuditsQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result<PagedResult<AuditDto>>> Handle(GetAuditsQuery request, CancellationToken cancellationToken)
    {
        // Sin filtros: los cambios de una cuenta desactivada siguen mostrando su nombre.
        var audits = _db.Audits.IgnoreQueryFilters();
        if (!string.IsNullOrWhiteSpace(request.Entidad))
            audits = audits.Where(a => a.AffectedEntity == request.Entidad);
        if (request.RegistroId is not null)
            audits = audits.Where(a => a.AffectedRecordId == request.RegistroId);

        var page = await audits
            .Include(a => a.User).ThenInclude(u => u!.Person)
            .Include(a => a.AuditActionType)
            .AsNoTracking()
            .OrderByDescending(a => a.Id)
            .ToPageAsync(request, cancellationToken);

        var names = await LoadNamesAsync(cancellationToken);
        var items = page.Items.Select(a => new AuditDto(
            a.Id, a.Timestamp, a.User?.Person.FullName(), a.AuditActionType!.Name,
            AuditLabels.Entity(a.AffectedEntity), a.AffectedRecordId, Changes(a, names))).ToList();
        return new PagedResult<AuditDto>(items, page.TotalCount, page.PageNumber, page.PageSize);
    }

    /// <summary>Nombres para los campos que guardan un id: se lee «Programada» y no «2».</summary>
    private async Task<Dictionary<string, Dictionary<int, string>>> LoadNamesAsync(CancellationToken cancellationToken)
    {
        var people = await _db.Users.IgnoreQueryFilters()
            .Where(u => u.UserRoles.Any(r => r.Role!.Name != RoleNames.Customer))
            .Select(u => new { u.Id, Name = u.Person!.FirstName + " " + u.Person.LastName })
            .ToDictionaryAsync(u => u.Id, u => u.Name, cancellationToken);
        return new Dictionary<string, Dictionary<int, string>>
        {
            [nameof(ServiceOrder.MechanicId)] = people,
            [nameof(ServiceOrder.ReceptionistId)] = people,
            [nameof(ServiceOrder.OrderStatusId)] = await _db.OrderStatuses
                .ToDictionaryAsync(s => s.Id, s => OrderStatusNames.Label(s.Name), cancellationToken),
            [nameof(ServiceOrder.ServiceTypeId)] = await _db.ServiceTypes.IgnoreQueryFilters()
                .ToDictionaryAsync(s => s.Id, s => s.Name, cancellationToken),
            [nameof(Invoice.PaymentMethodId)] = await _db.PaymentMethods.IgnoreQueryFilters()
                .ToDictionaryAsync(m => m.Id, m => m.Name, cancellationToken),
            [nameof(UserRole.RoleId)] = await _db.Roles.IgnoreQueryFilters()
                .ToDictionaryAsync(r => r.Id, r => r.Name, cancellationToken)
        };
    }

    private static List<FieldChangeDto> Changes(Audit audit, Dictionary<string, Dictionary<int, string>> names)
    {
        var before = Read(audit.PreviousValues);
        var after = Read(audit.NewValues);
        return before.Keys.Union(after.Keys)
            .Where(field => field != nameof(Audit.Id))
            .Select(field => new FieldChangeDto(
                AuditLabels.Field(field),
                Text(field, before.GetValueOrDefault(field), names),
                Text(field, after.GetValueOrDefault(field), names)))
            .Where(change => change.Antes is not null || change.Despues is not null)
            .ToList();
    }

    private static Dictionary<string, JsonElement> Read(string? json) =>
        json is null ? [] : JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json)!;

    private static string? Text(string field, JsonElement value, Dictionary<string, Dictionary<int, string>> names)
    {
        switch (value.ValueKind)
        {
            case JsonValueKind.Undefined or JsonValueKind.Null:
                return null;
            case JsonValueKind.True:
                return "Sí";
            case JsonValueKind.False:
                return "No";
            case JsonValueKind.Number when names.TryGetValue(field, out var known) && value.TryGetInt32(out var id) && known.TryGetValue(id, out var name):
                return name;
            case JsonValueKind.String when value.TryGetDateTime(out var date):
                return WorkshopSchedule.ToLocal(date.ToUniversalTime()).ToString("dd/MM/yyyy HH:mm");
            default:
                return value.ToString();
        }
    }
}
