using Application.Common;
using Application.DTOs;
using MediatR;
using System.Collections.Generic;

namespace Application.Features.Specialties.Queries.GetAllSpecialties;

public class GetAllSpecialtiesQuery : IRequest<Result<IEnumerable<SpecialtyDto>>>
{
}
