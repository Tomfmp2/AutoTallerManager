using Application.Abstractions;
using Application.Common;
using Application.Features.Clientes.Commands.CreateCliente;
using Application.Features.Usuarios;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Clientes.Commands.UpdateCliente;

public class UpdateClienteCommandHandler : IRequestHandler<UpdateClienteCommand, Result>
{
    private readonly IApplicationDbContext _db;

    public UpdateClienteCommandHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result> Handle(UpdateClienteCommand request, CancellationToken cancellationToken)
    {
        var customer = await _db.Customers
            .Include(c => c.Person)
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);
        if (customer is null)
            return Result.NotFound("Cliente no encontrado.");

        var phone = request.Telefono.Trim();
        if (await _db.IsPhoneTakenAsync(phone, customer.PersonId, cancellationToken))
            return Result.Failure("Ese teléfono ya está registrado.");

        (customer.Person!.FirstName, customer.Person.LastName) = CreateClienteCommandHandler.SplitName(request.Nombre);
        customer.Person.Phone = phone;
        customer.AddressStreet = request.Direccion;
        await _db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
