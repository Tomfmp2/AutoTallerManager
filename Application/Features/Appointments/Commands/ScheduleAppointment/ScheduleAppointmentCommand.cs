using Application.Abstractions;
using Application.Common;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace Application.Features.Appointments.Commands.ScheduleAppointment;

/// <summary>El cliente pide una cita para uno de sus vehículos.</summary>
public class ScheduleAppointmentCommand : IRequest<Result<int>>
{
    [JsonIgnore]
    public int UserId { get; set; }
    public int VehicleId { get; set; }
    public int ServiceTypeId { get; set; }
    public DateTime ScheduledDate { get; set; }
    public string? Observations { get; set; }
}

public class ScheduleAppointmentCommandHandler : IRequestHandler<ScheduleAppointmentCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public ScheduleAppointmentCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<int>> Handle(ScheduleAppointmentCommand request, CancellationToken cancellationToken)
    {
        // La misma respuesta si el vehículo no existe o es de otra persona: no se revela cuál de las dos.
        if (!await _context.Vehicles.AnyAsync(v => v.Id == request.VehicleId, cancellationToken) ||
            await _context.FindOwnerUserIdAsync(request.VehicleId, cancellationToken) != request.UserId)
            return Result<int>.NotFound("Vehículo no encontrado.");

        var order = new ServiceOrder
        {
            VehicleId = request.VehicleId,
            ServiceTypeId = request.ServiceTypeId,
            Observations = request.Observations
        };
        return await AppointmentBooking.BookAsync(_context, order, request.ScheduledDate, cancellationToken);
    }
}
