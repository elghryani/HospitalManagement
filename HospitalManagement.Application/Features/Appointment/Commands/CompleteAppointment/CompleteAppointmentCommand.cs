using MediatR;

namespace HospitalManagement.Application.Features.Appointment.Commands.CompleteAppointment
{
    public record CompleteAppointmentCommand(int Id) : IRequest<bool>;
}
