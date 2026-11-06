using FluentValidation;
using HospitalManagement.Application.Features.Appointments.Commands.CreateAppointment;

namespace HospitalManagement.Application.Features.Appointment.Commands.Create
{
    public class CreateAppointmentCommandValidator : AbstractValidator<CreateAppointmentCommand>
    {
        public CreateAppointmentCommandValidator()
        {
            RuleFor(x => x.PatientId)
                .GreaterThan(0).WithMessage("Patient ID is required.");

            RuleFor(x => x.DoctorId)
                .GreaterThan(0).WithMessage("Doctor ID is required.");

            RuleFor(x => x.AppointmentDate)
                .GreaterThan(DateOnly.FromDateTime(DateTime.Now)).WithMessage("Appointment date must be in the future.");

            RuleFor(x => x.SlotStartTime)
                .GreaterThan(TimeSpan.Zero).WithMessage("Slot start time is required.");

            RuleFor(x => x.PaymentMethod)
                .IsInEnum().WithMessage("Invalid payment method.");
        }

      
    }
}