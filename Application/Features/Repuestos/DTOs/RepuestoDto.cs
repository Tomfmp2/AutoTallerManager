using System.Linq.Expressions;
using Domain.Entities;

namespace Application.Features.Repuestos.DTOs;

public class RepuestoDto
{
    public int Id { get; set; }
    public string Codigo { get; set; } = null!;
    public string Descripcion { get; set; } = null!;
    public string? Marca { get; set; }
    public string? Ubicacion { get; set; }
    public decimal PrecioUnitario { get; set; }
    public int PartCategoryId { get; set; }
    public string Categoria { get; set; } = null!;
    public int StockActual { get; set; }
    public int StockMinimo { get; set; }
    public bool BajoMinimo { get; set; }

    public static readonly Expression<Func<Part, RepuestoDto>> Projection = part => new RepuestoDto
    {
        Id = part.Id,
        Codigo = part.Code,
        Descripcion = part.Description,
        Marca = part.PartBrand,
        Ubicacion = part.StorageLocation,
        PrecioUnitario = part.UnitPrice,
        PartCategoryId = part.PartCategoryId,
        Categoria = part.Category!.Name,
        StockActual = part.Stock,
        StockMinimo = part.MinimumStock,
        BajoMinimo = part.Stock <= part.MinimumStock
    };
}
