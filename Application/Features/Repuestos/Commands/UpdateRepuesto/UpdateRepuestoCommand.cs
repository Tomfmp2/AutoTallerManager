using Application.Common;
using MediatR;
using System.Text.Json.Serialization;

namespace Application.Features.Repuestos.Commands.UpdateRepuesto;

public class UpdateRepuestoCommand : IRequest<Result>
{
    [JsonIgnore]
    public int Id { get; set; }
    public string Descripcion { get; set; } = null!;
    public decimal PrecioUnitario { get; set; }
    /// <summary>Unidades contadas en la bodega; así se repone o se corrige el inventario.</summary>
    public int StockActual    { get; set; }
    public int StockMinimo    { get; set; }
    public string? Ubicacion  { get; set; }
    public string? Marca      { get; set; }
}
