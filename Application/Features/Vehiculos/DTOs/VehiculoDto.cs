using System.Linq.Expressions;
using Domain.Entities;

namespace Application.Features.Vehiculos.DTOs;

public class VehiculoDto
{
    public int Id { get; set; }
    public string? Placa { get; set; }
    public string? VIN { get; set; }
    public string Marca { get; set; } = null!;
    public string Modelo { get; set; } = null!;
    public int Anio { get; set; }
    public string Color { get; set; } = null!;
    public int Kilometraje { get; set; }
    public string? Notas { get; set; }
    public int? PropietarioId { get; set; }
    public string? PropietarioActual { get; set; }
    public int TotalOrdenesServicio { get; set; }
    public DateTime CreatedAt { get; set; }

    public static readonly Expression<Func<Vehicle, VehiculoDto>> Projection = vehicle => new VehiculoDto
    {
        Id = vehicle.Id,
        Placa = vehicle.LicensePlate,
        VIN = vehicle.VIN,
        Marca = vehicle.Model!.Brand!.BrandName,
        Modelo = vehicle.Model.ModelName,
        Anio = vehicle.Year,
        Color = vehicle.Color!.ColorName,
        Kilometraje = vehicle.Mileage,
        Notas = vehicle.Notes,
        PropietarioId = vehicle.OwnerHistories.Where(h => h.EndDate == null).Select(h => (int?)h.CustomerId).FirstOrDefault(),
        PropietarioActual = vehicle.OwnerHistories
            .Where(h => h.EndDate == null)
            .Select(h => h.Customer!.Person!.FirstName + " " + h.Customer.Person.LastName)
            .FirstOrDefault(),
        TotalOrdenesServicio = vehicle.ServiceOrders.Count,
        CreatedAt = vehicle.CreatedAt
    };
}
