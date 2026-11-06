using FluentValidation;
using HospitalManagement.Domain.Enums;

namespace HospitalManagement.Application.Features.Appointment.Commands.ConfirmAppointment
{
    public class ConfirmAppointmentCommandValidator : AbstractValidator<ConfirmAppointmentCommandResponse>
    {
        public ConfirmAppointmentCommandValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Appointment ID is required.");
            RuleFor(x => x.PaymentMethod).Must(x => x == enPaymentMethod.Cash || x == enPaymentMethod.CreditCard).WithMessage("Payment method is required.");
        }
    }
}