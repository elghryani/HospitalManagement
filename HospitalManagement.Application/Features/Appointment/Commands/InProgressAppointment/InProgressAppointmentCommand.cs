using MediatR;

namespace HospitalManagement.Application.Features.Appointment.Commands.InProgressAppointment
{
    public record InProgressAppointmentCommand(
        int Id
    ) : IRequest<bool>;
}