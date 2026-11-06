using HospitalManagement.Application.Features.Patient.Command.Update;
using HospitalManagement.Application.Features.Patient.Queries.GetPatientProfile;
using HospitalManagement.Application.Features.Patient.Queries.LookupPatientByPhone;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.Api.Controllers;

[Route("api/patients")]
[ApiController]
public class patientController(IMediator mediator) : ControllerBase
{
    [HttpGet("lookup-by-phone")]
    [Authorize(Roles = "Receptionist")]
    public async Task<ActionResult<LookupPatientByPhoneResponse?>> LookupPatientByPhone([FromQuery] string phone)
    {
        var result = await mediator.Send(new LookupPatientByPhoneQuery(phone));
        return Ok(result);
    }

    [HttpGet]
    [Authorize(Roles = "Patient")]
    public async Task<ActionResult> GetMyProfile()
    {
        var profile = await mediator.Send(new GetPatientProfileQuery());
        return Ok(profile);
    }

    [HttpPut]
    [Authorize(Roles = "Patient")]
    public async Task<IActionResult> UpdatePatient([FromBody] UpdatePatientCommand command)
    {
        await mediator.Send(command);
        return Ok();
    }
}
