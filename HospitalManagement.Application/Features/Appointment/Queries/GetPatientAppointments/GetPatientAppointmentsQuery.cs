using MediatR;

namespace HospitalManagement.Application.Features.Appointment.Queries.GetPatientAppointments;

public record GetPatientAppointmentsQuery : IRequest<List<PatientAppointmentResponse>>;
