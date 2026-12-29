using Application.Common;
using Application.Features.OrdenesServicio.DTOs;
using MediatR;

namespace Application.Features.OrdenesServicio.Queries.GetAllOrdenesServicio;

public class GetAllOrdenesServicioQuery : PagedQuery, IRequest<Result<PagedResult<OrdenServicioDto>>>
{
    /// <summary>Estados que interesan. Vacío: todos.</summary>
    public string[] Estados { get; set; } = [];
    public int? MecanicoId { get; set; }
    /// <summary>Placa o dueño.</summary>
    public string? Search { get; set; }
}
