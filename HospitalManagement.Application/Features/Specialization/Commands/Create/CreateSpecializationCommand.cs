using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagement.Application.Features.Specialization.Commands.Create
{
    public record CreateSpecializationCommand(
        string Name
        ) : IRequest<int>;
}
