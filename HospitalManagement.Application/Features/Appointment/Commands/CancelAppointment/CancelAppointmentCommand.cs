using MediatR;

namespace HospitalManagement.Application.Features.Appointment.Commands.CancelAppointment
{
    public record CancelAppointmentCommand(
        int Id
    ) : IRequest<bool>;
}