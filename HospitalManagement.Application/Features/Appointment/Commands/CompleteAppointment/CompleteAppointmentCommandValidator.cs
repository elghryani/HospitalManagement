using FluentValidation;

namespace HospitalManagement.Application.Features.Appointment.Commands.CompleteAppointment
{
    public class CompleteAppointmentCommandValidator : AbstractValidator<CompleteAppointmentCommand>
    {
        public CompleteAppointmentCommandValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Appointment ID is required.");
        }
    }
}
