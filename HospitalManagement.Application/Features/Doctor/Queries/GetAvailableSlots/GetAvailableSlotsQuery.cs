using MediatR;

namespace HospitalManagement.Application.Features.Doctor.Queries.GetAvailableSlots;

// نغير نوع الـ Return هنا ليصبح AvailableTimeResponse
public sealed record GetAvailableSlotsQuery(int DoctorId, DateOnly Date)
    : IRequest<IEnumerable<AvailableTimeResponse>>;