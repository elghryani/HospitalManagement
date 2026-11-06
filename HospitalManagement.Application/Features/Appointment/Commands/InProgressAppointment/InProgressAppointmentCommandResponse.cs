using MediatR;

namespace HospitalManagement.Application.Features.Appointment.Commands.InProgressAppointment
{
    public record InProgressAppointmentCommandResponse(
        int Id
    ) : IRequest<bool>;
}