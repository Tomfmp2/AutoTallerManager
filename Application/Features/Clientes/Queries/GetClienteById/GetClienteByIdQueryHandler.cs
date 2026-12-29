using Application.Abstractions;
using Application.Common;
using Application.Features.Clientes.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Clientes.Queries.GetClienteById;

public class GetClienteByIdQueryHandler : IRequestHandler<GetClienteByIdQuery, Result<ClienteDto>>
{
    private readonly IApplicationDbContext _db;

    public GetClienteByIdQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result<ClienteDto>> Handle(GetClienteByIdQuery request, CancellationToken cancellationToken)
    {
        var customer = await _db.Customers
            .Where(c => c.Id == request.Id)
            .Select(ClienteDto.Projection)
            .FirstOrDefaultAsync(cancellationToken);
        return customer is null ? Result<ClienteDto>.NotFound("Cliente no encontrado.") : customer;
    }
}
