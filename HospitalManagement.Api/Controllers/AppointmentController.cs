using HospitalManagement.Application.Features.Appointment.Commands.CancelAppointment;
using HospitalManagement.Application.Features.Appointment.Commands.CheckInAppointment;
using HospitalManagement.Application.Features.Appointment.Commands.ConfirmAppointment;
using HospitalManagement.Application.Features.Appointment.Commands.CompleteAppointment;
using HospitalManagement.Application.Features.Appointment.Commands.InProgressAppointment;
using HospitalManagement.Application.Features.Appointment.Queries.GetAppointmentById;
using HospitalManagement.Application.Features.Appointment.Queries.GetDoctorAppointment;
using HospitalManagement.Application.Features.Appointment.Queries.GetPendingPaymentsQuery;
using HospitalManagement.Application.Features.Appointment.Queries.GetPatientAppointments;
using HospitalManagement.Application.Features.Appointment.Queries.GetReceptionAppointments;
using HospitalManagement.Application.Features.Appointments.Commands.CreateAppointment;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.Api.Controllers
{
    [Route("api/appointments")]
    [ApiController]
    public class AppointmentController(IMediator _mediator) : ControllerBase
    {


        [HttpPost]
        [Authorize(Roles = "Patient, Receptionist")]
        public async Task<IActionResult> CreateAppointment(CreateAppointmentCommand command)
        {
            var appointmentId = await _mediator.Send(command);
            // تأكد أن appointmentId ليس صفراً أو قيمة فارغة
            return CreatedAtAction(nameof(GetAppointmentById), new { id = appointmentId }, command);
        }

        [HttpGet("patient")]
        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> GetPatientAppointments()
        {
            var result = await _mediator.Send(new GetPatientAppointmentsQuery());
            return Ok(result);
        }

        [HttpGet("{id}", Name = "GetAppointmentById")] // أضفنا اسماً للمسار هنا
        [Authorize(Roles = "Patient, Receptionist, Doctor")]
        public async Task<IActionResult> GetAppointmentById(int id)
        {
            var appointment = await _mediator.Send(new GetAppointmentByIdQuery(id));
            return Ok(appointment);
        }

        [HttpPut("{id}/confirm")]
        [Authorize(Roles = "Accountant")]
        public async Task<IActionResult> ConfirmAppointment(ConfirmAppointmentCommand command)
        {
            var result = await _mediator.Send(new ConfirmAppointmentCommand(command.Id, command.PaymentMethod));
            return Ok(result);
        }

        [HttpPut("{id}/check-in")]
        [Authorize(Roles = "Receptionist")]
        public async Task<IActionResult> CheckInAppointment(CheckInAppointmentCommand command)
        {
            var result = await _mediator.Send(new CheckInAppointmentCommand(command.Id));
            return Ok(result);
        }

        [HttpPut("{id}/cancel")]
        [Authorize(Roles = "Receptionist , Patient")]
        public async Task<IActionResult> CancelAppointment(CancelAppointmentCommandResponse command)
        {
            var result = await _mediator.Send(new CancelAppointmentCommand(command.Id));
            return Ok(result);
        }

        [HttpGet("doctor")]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> GetDoctorAppointments([FromQuery] string? status)
        {
            // أرسلنا الحالة للـ Query، وإذا كانت null سيتعامل معها الـ Handler الذي كتبناه سابقاً
            var result = await _mediator.Send(new GetDoctorAppointmentsQuery(status));
            return Ok(result);
        }

        [HttpGet("pending-payments")]
        [Authorize(Roles = "Accountant")]
        public async Task<IActionResult> GetPendingPayments([FromQuery] bool showAll)
        {
            var result = await _mediator.Send(new GetPendingPaymentsQuery(showAll));
            return Ok(result);
        }

        [HttpGet("reception/all")]
        [Authorize(Roles = "Receptionist")]
        public async Task<IActionResult> GetReceptionAllAppointments([FromQuery] string? patientName)
        {
            var result = await _mediator.Send(new GetReceptionAllAppointmentsQuery(patientName));
            return Ok(result);
        }

        [HttpGet("reception/check-in-queue")]
        [Authorize(Roles = "Receptionist")]
        public async Task<IActionResult> GetReceptionCheckInQueue([FromQuery] string? patientName)
        {
            var result = await _mediator.Send(new GetReceptionCheckInQueueQuery(patientName));
            return Ok(result);
        }

        [HttpPut("{id}/in-progress")]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> InProgressAppointment(InProgressAppointmentCommand command)
        {
            var result = await _mediator.Send(new InProgressAppointmentCommand(command.Id));
            return Ok(result);
        }

        [HttpPut("{id}/complete")]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> CompleteAppointment(CompleteAppointmentCommand command)
        {
            var result = await _mediator.Send(new CompleteAppointmentCommand(command.Id));
            return Ok(result);
        }

    }


}