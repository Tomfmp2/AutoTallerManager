using Application.Abstractions;
using Application.Common;
using Domain.Entities;
using MediatR;

namespace Application.Features.OrdenesServicio.Commands.CreateOrdenServicio;

public class CreateOrdenServicioCommand : IRequest<Result<int>>
{
    public int VehicleId              { get; set; }
    public int ServiceTypeId          { get; set; }
    public int? MechanicId            { get; set; }
    public int? ReceptionistId        { get; set; }
    public int OrderStatusId          { get; set; } = 1; // default: Pendiente
    public DateTime? FechaEstimada    { get; set; }
    public DateTime? ScheduledDate    { get; set; }
    public string? Observaciones      { get; set; }
}

public class CreateOrdenServicioCommandHandler : IRequestHandler<CreateOrdenServicioCommand, Result<int>>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateOrdenServicioCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> Handle(CreateOrdenServicioCommand request, CancellationToken cancellationToken)
    {
        var activeOrders = await _unitOfWork.Repository<ServiceOrder>().GetAsync(
            predicate: o => o.VehicleId == request.VehicleId && o.OrderStatus != null && !o.OrderStatus.IsFinal,
            includes: new[] { "OrderStatus" },
            cancellationToken: cancellationToken);

        if (activeOrders.Any())
        {
            return Result<int>.Failure("El vehículo ya posee una orden de servicio activa que no ha finalizado.");
        }
        var order = new ServiceOrder
        {
            VehicleId              = request.VehicleId,
            ServiceTypeId          = request.ServiceTypeId,
            MechanicId             = request.MechanicId,
            ReceptionistId         = request.ReceptionistId,
            OrderStatusId          = request.OrderStatusId,
            EntryDate              = DateTime.UtcNow,
            ScheduledDate          = request.ScheduledDate,
            EstimatedDeliveryDate  = request.FechaEstimada,
            Observations           = request.Observaciones
        };

        await _unitOfWork.Repository<ServiceOrder>().AddAsync(order, cancellationToken);
        await _unitOfWork.CommitAsync(cancellationToken);
        return Result<int>.Success(order.Id);
    }
}

