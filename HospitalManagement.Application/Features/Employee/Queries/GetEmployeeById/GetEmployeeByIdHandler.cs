using HospitalManagement.Application.Exceptions;
using HospitalManagement.Application.Interfaces;
using MediatR;

namespace HospitalManagement.Application.Features.Employee.Queries.GetEmployeeById;

public class GetEmployeeByIdHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetEmployeeByIdQuery, GetEmployeeByIdResponse?>
{
    public async Task<GetEmployeeByIdResponse?> Handle(
        GetEmployeeByIdQuery request,
        CancellationToken cancellationToken)
    {
        var employee = await unitOfWork.Repository<Domain.Entities.Employee>().GetProjectedAsync(
            e => e.Id == request.Id,
            e => new GetEmployeeByIdResponse(
                e.Id,
                e.User!.Name,
                e.User!.PhoneNumber,
                e.EmployeeTypeId!.Value));

        if (employee is null)
            throw new NotFoundException(nameof(Domain.Entities.Employee), request.Id);

        return employee;
    }
}
