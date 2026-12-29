using Application.Abstractions;
using Application.Common;
using Application.Features.Usuarios;
using Domain.Entities;
using MediatR;

namespace Application.Features.Clientes.Commands.CreateCliente;

/// <summary>Recepción registra a un cliente que llegó al taller. No le crea cuenta para entrar.</summary>
public class CreateClienteCommandHandler : IRequestHandler<CreateClienteCommand, Result<int>>
{
    private readonly IApplicationDbContext _db;

    public CreateClienteCommandHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result<int>> Handle(CreateClienteCommand request, CancellationToken cancellationToken)
    {
        var (firstName, lastName) = SplitName(request.Nombre);
        var person = await _db.CreatePersonAsync(firstName, lastName, request.Correo, request.Telefono, cancellationToken);
        if (person.IsFailure)
            return Result<int>.From(person);

        var customer = new Customer { Person = person.Value, AddressStreet = request.Direccion };
        _db.Customers.Add(customer);
        await _db.SaveChangesAsync(cancellationToken);
        return customer.Id;
    }

    internal static (string First, string Last) SplitName(string fullName)
    {
        var names = fullName.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return (names.ElementAtOrDefault(0) ?? string.Empty, names.ElementAtOrDefault(1) ?? string.Empty);
    }
}
