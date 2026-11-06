using HospitalManagement.Application.Features.Specialization.Commands.Create;
using HospitalManagement.Application.Features.Specialization.Commands.Update;
using HospitalManagement.Application.Features.Specialization.Queries;
using HospitalManagement.Application.Features.Specialization.Queries.GetAll;
using HospitalManagement.Application.Features.Specialization.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.Api.Controllers
{
    [Route("api/specializations")]
    [ApiController]
    public class SpecializationsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SpecializationsController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpPost]
        public async Task<IActionResult> CreateSpecialization(CreateSpecializationCommand command)
        {
            var specializationId = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetSpecializationById), new { id = specializationId }, null);
        }

        [HttpGet]
        public async Task<ActionResult> GetAllSpecialization()
        {


            return Ok(await _mediator.Send(new GetSpecializationAllQuery()));
        }



        [HttpGet("{id}")]
        public async Task<IActionResult> GetSpecializationById(int id)
        {
            var specialization = await _mediator.Send(new GetSpecializationByIdQuery(id));
            return Ok(specialization);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSpecialization(int id,[FromBody] UpdateSpecializationCommand command)
        {

            var updateCommand = command with { Id = id };

            await _mediator.Send(command);
            return NoContent();
        }
    }
}
