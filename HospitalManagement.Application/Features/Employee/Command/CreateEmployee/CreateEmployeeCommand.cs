using HospitalManagement.Domain.Enums;
using MediatR;

namespace HospitalManagement.Application.Features.Employee.Command.CreateEmployee
{
    public record CreateEmployeeCommand(
        string Name,
        string PhoneNumber,
        string Password,
        DateOnly DateOfBirth,
        short NationalityId,
        short EmployeeTypeId
    ) : IRequest<int>;
}