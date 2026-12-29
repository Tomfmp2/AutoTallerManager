using Application.Common;
using Application.Features.Vehiculos.DTOs;
using MediatR;

namespace Application.Features.Vehiculos.Queries.GetAllVehiculos;

public class GetAllVehiculosQuery : PagedQuery, IRequest<Result<PagedResult<VehiculoDto>>>
{
    /// <summary>Placa, VIN o dueño.</summary>
    public string? Search { get; set; }
    public int? PropietarioId { get; set; }
}
