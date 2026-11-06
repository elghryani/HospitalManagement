using MediatR;

namespace HospitalManagement.Application.Features.Appointment.Queries.GetReceptionAppointments;

public record GetReceptionCheckInQueueQuery(string? PatientName)
    : IRequest<List<ReceptionAppointmentListItem>>;
