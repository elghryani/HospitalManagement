using MediatR;

namespace HospitalManagement.Application.Features.Employee.Command.DeleteEmployee
{
    public record DeleteEmployeeCommand(int EmployeeId) : IRequest<Unit>;
}
