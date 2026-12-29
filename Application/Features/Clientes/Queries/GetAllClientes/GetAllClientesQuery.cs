using Application.Common;
using Application.Features.Clientes.DTOs;
using MediatR;

namespace Application.Features.Clientes.Queries.GetAllClientes;

public class GetAllClientesQuery : PagedQuery, IRequest<Result<PagedResult<ClienteDto>>>
{
    /// <summary>Nombre, teléfono o correo.</summary>
    public string? Search { get; set; }
}
