using Application.Abstractions;
using Application.Common;
using Application.DTOs;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Features.Specialties.Queries.GetAllSpecialties;

public class GetAllSpecialtiesQueryHandler : IRequestHandler<GetAllSpecialtiesQuery, Result<IEnumerable<SpecialtyDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllSpecialtiesQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<IEnumerable<SpecialtyDto>>> Handle(GetAllSpecialtiesQuery request, CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.Repository<MechanicSpecialty>();
        var specialties = await repo.GetAsync(
            predicate: s => s.IsActive,
            orderBy: q => q.OrderBy(s => s.Name),
            disableTracking: true,
            cancellationToken: cancellationToken
        );

        var dtos = specialties.Select(s => new SpecialtyDto
        {
            Id = s.Id,
            Name = s.Name,
            Description = s.Description
        });

        return Result<IEnumerable<SpecialtyDto>>.Success(dtos);
    }
}
