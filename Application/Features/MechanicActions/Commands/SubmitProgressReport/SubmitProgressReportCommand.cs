using Application.Abstractions;
using Application.Common;
using Domain.Entities;
using MediatR;
using System.Text.Json.Serialization;

namespace Application.Features.MechanicActions.Commands.SubmitProgressReport;

public class SubmitProgressReportCommand : IRequest<Result<int>>
{
    [JsonIgnore]
    public int MechanicId { get; set; }
    [JsonIgnore]
    public int ServiceOrderId { get; set; }
    public string ReportText { get; set; } = string.Empty;
}

public class SubmitProgressReportCommandHandler : IRequestHandler<SubmitProgressReportCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public SubmitProgressReportCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<int>> Handle(SubmitProgressReportCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.ReportText))
            return Result<int>.Failure("Escribe el avance.");

        var found = await _context.FindStartedOrderAsync(request.ServiceOrderId, request.MechanicId, cancellationToken);
        if (found.IsFailure)
            return Result<int>.From(found);

        var report = new ServiceOrderReport
        {
            ServiceOrderId = request.ServiceOrderId,
            MechanicId = request.MechanicId,
            ReportText = request.ReportText.Trim()
        };
        _context.ServiceOrderReports.Add(report);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(report.Id);
    }
}
