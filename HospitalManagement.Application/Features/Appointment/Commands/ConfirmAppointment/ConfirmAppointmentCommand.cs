using HospitalManagement.Domain.Enums;
using MediatR;

namespace HospitalManagement.Application.Features.Appointment.Commands.ConfirmAppointment
{
    public record ConfirmAppointmentCommand(
        int Id,
        enPaymentMethod PaymentMethod
    ) : IRequest<bool>;
}