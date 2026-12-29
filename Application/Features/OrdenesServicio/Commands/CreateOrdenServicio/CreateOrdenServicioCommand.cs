using Application.Abstractions;
using Application.Common;
using Application.Features.Appointments;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace Application.Features.OrdenesServicio.Commands.CreateOrdenServicio;

/// <summary>Recepción agenda una cita a nombre de un cliente.</summary>
public class CreateOrdenServicioCommand : IRequest<Result<int>>
{
    [JsonIgnore]
    public int ReceptionistId { get; set; }
    public int VehicleId { get; set; }
    public int ServiceTypeId { get; set; }
    public DateTime ScheduledDate { get; set; }
    public string? Observaciones { get; set; }
}

public class CreateOrdenServicioCommandHandler : IRequestHandler<CreateOrdenServicioCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreateOrdenServicioCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<int>> Handle(CreateOrdenServicioCommand request, CancellationToken cancellationToken)
    {
        if (!await _context.Vehicles.AnyAsync(v => v.Id == request.VehicleId, cancellationToken))
            return Result<int>.NotFound("Vehículo no encontrado.");

        var order = new ServiceOrder
        {
            VehicleId = request.VehicleId,
            ServiceTypeId = request.ServiceTypeId,
            ReceptionistId = request.ReceptionistId,
            Observations = request.Observaciones
        };
        return await AppointmentBooking.BookAsync(_context, order, request.ScheduledDate, cancellationToken);
    }
}
