using MediatR;

namespace HospitalManagement.Application.Features.Employee.Queries.GetEmployeeById;

public record GetEmployeeByIdQuery(int Id) : IRequest<GetEmployeeByIdResponse?>;
