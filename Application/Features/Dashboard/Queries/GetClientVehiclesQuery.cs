using Application.Abstractions;
using Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Dashboard.Queries;

public record GetClientVehiclesQuery(int UserId) : IRequest<Result<List<ClientVehicleDto>>>;

public class ClientVehicleDto
{
    public int Id { get; set; }
    public string Marca { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public int Anio { get; set; }
    public string Color { get; set; } = string.Empty;
    public string? Placa { get; set; }
    public int Kilometraje { get; set; }
    /// <summary>Estado de la orden abierta, o null si el vehículo no está en el taller ni tiene cita.</summary>
    public string? EstadoOrdenActiva { get; set; }
}

public class GetClientVehiclesQueryHandler : IRequestHandler<GetClientVehiclesQuery, Result<List<ClientVehicleDto>>>
{
    private readonly IApplicationDbContext _db;

    public GetClientVehiclesQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result<List<ClientVehicleDto>>> Handle(GetClientVehiclesQuery request, CancellationToken cancellationToken) =>
        await _db.Vehicles
            .Where(v => _db.OwnedVehicleIds(request.UserId).Contains(v.Id))
            .OrderBy(v => v.Id)
            .Select(v => new ClientVehicleDto
            {
                Id = v.Id,
                Marca = v.Model!.Brand!.BrandName,
                Modelo = v.Model.ModelName,
                Anio = v.Year,
                Color = v.Color!.ColorName,
                Placa = v.LicensePlate,
                Kilometraje = v.Mileage,
                EstadoOrdenActiva = v.ServiceOrders
                    .Where(o => !o.OrderStatus!.IsFinal)
                    .Select(o => o.OrderStatus!.Name)
                    .FirstOrDefault()
            })
            .ToListAsync(cancellationToken);
}
