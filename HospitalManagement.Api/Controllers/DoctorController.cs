using HospitalManagement.Application.Features.Doctor.Commands.Delete;
using HospitalManagement.Application.Features.Doctor.Queries.GetAvailableDaysQuery;
using HospitalManagement.Application.Features.Doctor.Queries.GetAvailableSlots;
using HospitalManagement.Application.Features.Doctor.Queries.GetDoctorById;
using HospitalManagement.Application.Features.Doctor.Queries.GetDoctorBySpecializationId;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.Api.Controllers
{
    [Route("api/doctors")]
    [ApiController]
    public class DoctorController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DoctorController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateDoctor(CreateDoctorCommand command)
        {
            var doctorId = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetDoctorById), new { id = doctorId }, null);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetDoctorById(int id)
        {
            var doctor = await _mediator.Send(new GetDoctorByIdQuery(id));
            if (doctor == null)
            {
                return NotFound();
            }
            return Ok(doctor);
        }

        [HttpDelete("{id}")]
        [Authorize (Roles = "Admin")]
        public async Task<IActionResult> DeleteDoctor(int id)
        {
            var result = await _mediator.Send(new DeleteDoctorCommand(id));
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpGet]

        public async Task<ActionResult> GetAllDoctorBySpecialization([FromQuery] int? SpecializationId)
        {
            var doctors = await _mediator.Send(new GetDoctorsQuery(SpecializationId));

            return Ok(doctors);
        }

        [HttpGet("available-slots")]
        public async Task<IActionResult> GetAvailableSlots([FromQuery] GetAvailableSlotsQuery query)
        {
            var result = await _mediator.Send(query);

            return Ok(result);
        }

        [HttpGet("available-days")]
        public async Task<IActionResult> GetAvailableDays([FromQuery] GetAvailableDaysQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }
    }
}
