using Application.Abstractions;
using Application.Common;
using Application.Features.Facturas.DTOs;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Facturas.Queries.GetFacturaByOrdenId;

public class GetFacturaByOrdenIdQuery : IRequest<Result<FacturaDto>>
{
    public int OrdenId { get; set; }
}

public class GetFacturaByOrdenIdQueryHandler : IRequestHandler<GetFacturaByOrdenIdQuery, Result<FacturaDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly IMapper _mapper;

    public GetFacturaByOrdenIdQueryHandler(IApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<Result<FacturaDto>> Handle(GetFacturaByOrdenIdQuery request, CancellationToken cancellationToken)
    {
        var factura = await _db.Invoices
            .Include(f => f.ServiceOrder).ThenInclude(o => o!.Vehicle).ThenInclude(v => v!.OwnerHistories).ThenInclude(h => h.Customer).ThenInclude(c => c!.Person)
            .Include(f => f.Details)
            .FirstOrDefaultAsync(f => f.ServiceOrderId == request.OrdenId, cancellationToken);

        if (factura == null)
            return Result<FacturaDto>.Failure("Factura no encontrada para esta orden.");

        return Result<FacturaDto>.Success(_mapper.Map<FacturaDto>(factura));
    }
}
