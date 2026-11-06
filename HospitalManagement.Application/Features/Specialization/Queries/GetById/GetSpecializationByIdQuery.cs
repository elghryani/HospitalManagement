using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagement.Application.Features.Specialization.Queries.GetById
{
    public record GetSpecializationByIdQuery(int Id) : IRequest<SpecializationResponse>;
}
