using System.Linq.Expressions;
using Domain.Entities;

namespace Application.Features.Clientes.DTOs;

public class ClienteDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public string? Telefono { get; set; }
    public string? Correo { get; set; }
    public string? Direccion { get; set; }
    public int TotalVehiculos { get; set; }
    public DateTime CreatedAt { get; set; }

    public static readonly Expression<Func<Customer, ClienteDto>> Projection = customer => new ClienteDto
    {
        Id = customer.Id,
        Nombre = customer.Person!.FirstName + " " + customer.Person.LastName,
        // Los clientes antiguos de recepción guardaban el teléfono en su propia tabla.
        Telefono = customer.Person.Phone ?? customer.Person.Phones.Select(p => p.PhoneNumber).FirstOrDefault(),
        Correo = customer.Person.Emails
            .OrderByDescending(e => e.IsPrimary)
            .Select(e => e.EmailUser + "@" + e.EmailDomain!.Domain)
            .FirstOrDefault(),
        Direccion = customer.AddressStreet,
        TotalVehiculos = customer.VehicleOwnerHistories.Count(h => h.EndDate == null),
        CreatedAt = customer.CreatedAt
    };
}
