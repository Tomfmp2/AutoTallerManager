using Application.Common;
using Domain.Entities;

namespace Application.Features.OrdenesServicio.DTOs;

public class OrdenServicioDto
{
    public int Id { get; set; }
    public string NumeroOrden { get; set; } = null!;
    public string Estado { get; set; } = null!;

    public int VehicleId { get; set; }
    /// <summary>Es null si el vehículo se registró sin placa.</summary>
    public string? VehiclePlaca { get; set; }
    public string VehiculoNombre { get; set; } = null!;
    public string ClienteNombre { get; set; } = null!;

    public string TipoServicio { get; set; } = null!;
    public decimal MontoEstimado { get; set; }

    public int? MecanicoId { get; set; }
    public string? MecanicoNombre { get; set; }

    /// <summary>Lo que pidió el cliente y las notas que se fueron sumando.</summary>
    public string? Descripcion { get; set; }
    /// <summary>Último diagnóstico o informe final del mecánico.</summary>
    public string? TrabajoRealizado { get; set; }

    public DateTime FechaIngreso { get; set; }
    public DateTime? FechaProgramada { get; set; }
    public DateTime? FechaInicio { get; set; }
    public DateTime? FechaEntregaEstimada { get; set; }
    public DateTime? FechaEntrega { get; set; }

    public int? FacturaId { get; set; }
    public string? EstadoFactura { get; set; }
    public decimal? TotalFactura { get; set; }

    public List<OrdenServicioRepuestoDto> Repuestos { get; set; } = new();

    /// <summary>La orden debe venir con <see cref="ServiceOrderExtensions.IncludeDetails"/>.</summary>
    public static OrdenServicioDto From(ServiceOrder order) => new()
    {
        Id = order.Id,
        NumeroOrden = order.Number(),
        Estado = order.OrderStatus!.Name,
        VehicleId = order.VehicleId,
        VehiclePlaca = order.Vehicle!.LicensePlate,
        VehiculoNombre = order.Vehicle.ModelName(),
        ClienteNombre = order.Vehicle.CurrentOwner()?.Person.FullName() ?? string.Empty,
        TipoServicio = order.ServiceType!.Name,
        MontoEstimado = (order.ServiceType.EstimatedDurationHours ?? 0) * order.ServiceType.PricePerHour,
        MecanicoId = order.MechanicId,
        MecanicoNombre = order.Mechanic?.Person.FullName(),
        Descripcion = order.Observations,
        TrabajoRealizado = order.WorkPerformed,
        FechaIngreso = order.EntryDate,
        FechaProgramada = order.ScheduledDate,
        FechaInicio = order.ActualStartDate,
        FechaEntregaEstimada = order.EstimatedDeliveryDate,
        FechaEntrega = order.ActualDeliveryDate,
        FacturaId = order.Invoice?.Id,
        EstadoFactura = order.Invoice?.PaymentStatus,
        TotalFactura = order.Invoice?.Total,
        Repuestos = order.ServiceOrderParts.Select(OrdenServicioRepuestoDto.From).ToList()
    };
}

public class OrdenServicioRepuestoDto
{
    public int PartId { get; set; }
    public string Codigo { get; set; } = null!;
    public string Descripcion { get; set; } = null!;
    public int Cantidad { get; set; }

    public static OrdenServicioRepuestoDto From(ServiceOrderPart line) => new()
    {
        PartId = line.PartId,
        Codigo = line.Part!.Code,
        Descripcion = line.Part.Description,
        Cantidad = line.Quantity
    };
}
