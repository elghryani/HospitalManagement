namespace HospitalManagement.Application.Features.Employee.Queries.GetEmployeeById;

public record GetEmployeeByIdResponse(
    int Id,
    string Name,
    string PhoneNumber,
    short EmployeeTypeId);
