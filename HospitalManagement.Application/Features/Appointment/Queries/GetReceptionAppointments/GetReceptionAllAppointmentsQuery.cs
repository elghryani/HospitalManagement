using MediatR;

namespace HospitalManagement.Application.Features.Appointment.Queries.GetReceptionAppointments;

public record GetReceptionAllAppointmentsQuery(string? PatientName)
    : IRequest<List<ReceptionAppointmentListItem>>;
