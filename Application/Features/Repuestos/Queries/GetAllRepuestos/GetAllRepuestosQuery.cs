using Application.Common;
using Application.Features.Repuestos.DTOs;
using MediatR;

namespace Application.Features.Repuestos.Queries.GetAllRepuestos;

public class GetAllRepuestosQuery : PagedQuery, IRequest<Result<PagedResult<RepuestoDto>>>
{
    /// <summary>Código, descripción o marca.</summary>
    public string? Search { get; set; }
    public bool SoloBajoMinimo { get; set; }
}
