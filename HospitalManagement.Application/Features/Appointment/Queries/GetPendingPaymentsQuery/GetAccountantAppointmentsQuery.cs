using MediatR;

namespace HospitalManagement.Application.Features.Appointment.Queries.GetPendingPaymentsQuery;

public record GetPendingPaymentsQuery(bool ShowAll) : IRequest<List<AccountantAppointmentsResponse>>;
