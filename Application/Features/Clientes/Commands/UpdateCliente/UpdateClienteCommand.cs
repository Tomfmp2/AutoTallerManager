using Application.Common;
using MediatR;
using System.Text.Json.Serialization;

namespace Application.Features.Clientes.Commands.UpdateCliente;

public class UpdateClienteCommand : IRequest<Result>
{
    [JsonIgnore]
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public string Telefono { get; set; } = null!;
    public string? Direccion { get; set; }
}
