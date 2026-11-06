using MediatR;

namespace HospitalManagement.Application.Features.Doctor.Queries.GetAvailableDaysQuery;

public record GetAvailableDaysQuery(int DoctorId) : IRequest<List<AvailableDayResponse>>;