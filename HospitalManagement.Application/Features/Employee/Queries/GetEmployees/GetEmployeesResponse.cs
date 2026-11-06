namespace HospitalManagement.Application.Features.Employee.Queries.GetEmployees
{
    public record GetEmployeesResponse(
        int Id,
        string Name,
        string PhoneNumber,
        short EmployeeTypeId);
}
