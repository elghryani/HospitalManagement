using MediatR;

namespace HospitalManagement.Application.Features.Appointment.Commands.CheckInAppointment
{
    public record CheckInAppointmentCommand(
        int Id
    ) : IRequest<bool>;
}