using HospitalManagement.Application.Features.Employee.Command.CreateEmployee;
using HospitalManagement.Application.Features.Employee.Command.DeleteEmployee;
using HospitalManagement.Application.Features.Employee.Queries.GetEmployeeById;
using HospitalManagement.Application.Features.Employee.Queries.GetEmployees;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.Api.Controllers;

[Route("api/employees")]
[ApiController]
[Authorize(Roles = "Admin")]
public class EmployeeController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateEmployee(CreateEmployeeCommand command)
    {
        var employeeId = await mediator.Send(command);
        return CreatedAtAction(nameof(GetEmployeeById), new { id = employeeId }, new { id = employeeId });
    }

    [HttpGet]
    public async Task<IActionResult> GetEmployees([FromQuery] short? employeeTypeId)
    {
        var employees = await mediator.Send(new GetEmployeesQuery(employeeTypeId));
        return Ok(employees);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetEmployeeById(int id)
    {
        var employee = await mediator.Send(new GetEmployeeByIdQuery(id));
        return Ok(employee);
    }

    [HttpDelete("{employeeId:int}")]
    public async Task<IActionResult> DeleteEmployee(int employeeId)
    {
        await mediator.Send(new DeleteEmployeeCommand(employeeId));
        return NoContent();
    }
}
