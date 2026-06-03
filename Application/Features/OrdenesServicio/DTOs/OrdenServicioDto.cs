namespace Application.Features.OrdenesServicio.DTOs;

public class OrdenServicioDto
{
    public int Id { get; set; }
    public string NumeroOrden { get; set; } = null!;
    public int VehicleId { get; set; }
    public string VehiclePlaca { get; set; } = null!;
    public string ClienteNombre { get; set; } = null!;
    public int ServiceTypeId { get; set; }
    public string TipoServicio { get; set; } = null!;
    public int AssignedMechanicId { get; set; }
    public string MecanicoNombre { get; set; } = null!;
    public string Estado { get; set; } = null!;
    public DateTime FechaIngreso { get; set; }
    public DateTime EstimatedDeliveryDate { get; set; }
    public decimal MontoEstimado { get; set; }
    public string? Descripcion { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ActualStartDate { get; set; }
    public List<OrdenServicioRepuestoDto> Repuestos { get; set; } = new();
}

public class OrdenServicioRepuestoDto
{
    public int PartId { get; set; }
    public string Codigo { get; set; } = null!;
    public string Descripcion { get; set; } = null!;
    public int Cantidad { get; set; }
}