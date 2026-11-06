using MediatR;

namespace HospitalManagement.Application.Features.Employee.Queries.GetEmployees
{
    public record GetEmployeesQuery(short? EmployeeTypeId = null)
        : IRequest<List<GetEmployeesResponse>>;
}
