using MediatR;

namespace HospitalManagement.Application.Features.Appointment.Commands.CheckInAppointment
{
    public record CheckInAppointmentCommandResponse(
        int Id
    ) : IRequest<bool>;
}