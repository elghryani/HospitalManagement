using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagement.Application.Features.Doctor.Commands.Delete
{
    public record DeleteDoctorCommand(int Id) : IRequest<bool>;
}
