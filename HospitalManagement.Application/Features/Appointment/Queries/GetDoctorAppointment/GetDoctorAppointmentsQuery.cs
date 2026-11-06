using MediatR;

namespace HospitalManagement.Application.Features.Appointment.Queries.GetDoctorAppointment;
public record GetDoctorAppointmentsQuery(string Status):IRequest<List<DoctorAppointmentResponse>>;
