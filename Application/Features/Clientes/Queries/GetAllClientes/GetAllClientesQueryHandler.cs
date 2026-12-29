using Application.Abstractions;
using Application.Common;
using Application.Features.Clientes.DTOs;
using MediatR;

namespace Application.Features.Clientes.Queries.GetAllClientes;

public class GetAllClientesQueryHandler : IRequestHandler<GetAllClientesQuery, Result<PagedResult<ClienteDto>>>
{
    private readonly IApplicationDbContext _db;

    public GetAllClientesQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result<PagedResult<ClienteDto>>> Handle(GetAllClientesQuery request, CancellationToken cancellationToken)
    {
        var customers = _db.Customers.AsQueryable();
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            customers = customers.Where(c =>
                (c.Person!.FirstName + " " + c.Person.LastName).ToLower().Contains(search) ||
                (c.Person.Phone != null && c.Person.Phone.Contains(search)) ||
                c.Person.Emails.Any(e => (e.EmailUser + "@" + e.EmailDomain!.Domain).ToLower().Contains(search)));
        }

        return await customers
            .OrderBy(c => c.Person!.FirstName).ThenBy(c => c.Person!.LastName).ThenBy(c => c.Id)
            .Select(ClienteDto.Projection)
            .ToPageAsync(request, cancellationToken);
    }
}
