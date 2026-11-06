using MediatR;

namespace HospitalManagement.Application.Features.Appointment.Queries.GetAppointmentById;
public record GetAppointmentByIdQuery(int AppointmentId) : IRequest<AppointmentResponse?>;