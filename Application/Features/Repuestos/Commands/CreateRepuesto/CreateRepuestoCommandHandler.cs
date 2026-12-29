using Application.Abstractions;
using Application.Common;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Repuestos.Commands.CreateRepuesto;

public class CreateRepuestoCommandHandler : IRequestHandler<CreateRepuestoCommand, Result<int>>
{
    private readonly IApplicationDbContext _db;

    public CreateRepuestoCommandHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result<int>> Handle(CreateRepuestoCommand request, CancellationToken cancellationToken)
    {
        var code = request.Codigo.Trim().ToUpperInvariant();
        if (await _db.Parts.IgnoreQueryFilters().AnyAsync(p => p.Code == code, cancellationToken))
            return Result<int>.Failure($"El código {code} ya está en uso.");
        if (!await _db.PartCategories.AnyAsync(c => c.Id == request.PartCategoryId, cancellationToken))
            return Result<int>.Failure("La categoría elegida no existe.");

        var part = new Part
        {
            PartCategoryId = request.PartCategoryId,
            Code = code,
            Description = request.Descripcion.Trim(),
            UnitPrice = request.PrecioUnitario,
            Stock = request.StockInicial,
            MinimumStock = request.StockMinimo,
            StorageLocation = request.Ubicacion,
            PartBrand = request.Marca
        };
        _db.Parts.Add(part);
        await _db.SaveChangesAsync(cancellationToken);
        return part.Id;
    }
}
