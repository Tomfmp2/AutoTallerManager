using Application.Abstractions;
using Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Admin.Audits;

/// <param name="Antes">Valores anteriores en JSON. Es null si el registro se creó en ese momento.</param>
/// <param name="Despues">Valores nuevos en JSON. Es null si el registro se borró.</param>
public record AuditDto(
    int Id, DateTime Fecha, string? Usuario, string Accion, string Entidad, int RegistroId, string? Antes, string? Despues);

/// <summary>Quién cambió qué, cuándo y qué decía antes.</summary>
public class GetAuditsQuery : PagedQuery, IRequest<Result<PagedResult<AuditDto>>>
{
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

        return await audits
            .OrderByDescending(a => a.Id)
            .Select(a => new AuditDto(
                a.Id,
                a.Timestamp,
                a.User == null ? null : a.User.Person!.FirstName + " " + a.User.Person.LastName,
                a.AuditActionType!.Name,
                a.AffectedEntity,
                a.AffectedRecordId,
                a.PreviousValues,
                a.NewValues))
            .ToPageAsync(request, cancellationToken);
    }
}
