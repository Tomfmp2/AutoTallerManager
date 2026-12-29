using Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Catalogs.Queries;

/// <summary>Una opción de una lista desplegable.</summary>
public record OptionDto(int Id, string Nombre);

public record GetPaymentMethodsQuery : IRequest<List<OptionDto>>;

public record GetPartCategoriesQuery : IRequest<List<OptionDto>>;

public record GetSpecialtiesQuery : IRequest<List<OptionDto>>;

public class GetOptionsQueryHandler :
    IRequestHandler<GetPaymentMethodsQuery, List<OptionDto>>,
    IRequestHandler<GetPartCategoriesQuery, List<OptionDto>>,
    IRequestHandler<GetSpecialtiesQuery, List<OptionDto>>
{
    private readonly IApplicationDbContext _db;

    public GetOptionsQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public Task<List<OptionDto>> Handle(GetPaymentMethodsQuery request, CancellationToken cancellationToken) =>
        _db.PaymentMethods.OrderBy(m => m.Id).Select(m => new OptionDto(m.Id, m.Name)).ToListAsync(cancellationToken);

    public Task<List<OptionDto>> Handle(GetPartCategoriesQuery request, CancellationToken cancellationToken) =>
        _db.PartCategories.OrderBy(c => c.Name).Select(c => new OptionDto(c.Id, c.Name)).ToListAsync(cancellationToken);

    public Task<List<OptionDto>> Handle(GetSpecialtiesQuery request, CancellationToken cancellationToken) =>
        _db.MechanicSpecialties
            .Where(s => s.IsActive)
            .OrderBy(s => s.Name)
            .Select(s => new OptionDto(s.Id, s.Name))
            .ToListAsync(cancellationToken);
}
