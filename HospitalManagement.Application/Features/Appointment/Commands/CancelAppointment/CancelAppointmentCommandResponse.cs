using MediatR;

namespace HospitalManagement.Application.Features.Appointment.Commands.CancelAppointment
{
    public record CancelAppointmentCommandResponse(
        int Id
    ) : IRequest<bool>;
}