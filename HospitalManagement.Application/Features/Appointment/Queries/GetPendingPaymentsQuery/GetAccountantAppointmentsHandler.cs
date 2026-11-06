using HospitalManagement.Domain.Enums;
using HospitalManagement.Application.Interfaces;
using MediatR;

namespace HospitalManagement.Application.Features.Appointment.Queries.GetPendingPaymentsQuery;

public class GetPendingPaymentsQueryHandler : IRequestHandler<GetPendingPaymentsQuery, List<AccountantAppointmentsResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetPendingPaymentsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<AccountantAppointmentsResponse>> Handle(GetPendingPaymentsQuery request, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(DateTime.Now);

        var appointments = await _unitOfWork.Repository<Domain.Entities.Appointment>().GetAllProjectedAsync(
            a => new AccountantAppointmentsResponse(
                a.Id,
                a.Patient!.User!.Name,
                a.Doctor!.Employee!.User!.Name,
                a.DoctorSchedule!.Day.ToString(),
                a.SlotStartTime,
                a.AppointmentDate,
                a.Status.ToString()
            ),
            a => !a.IsPaid &&
                 a.Status != enAppointmentStatus.Cancelled &&
                 (request.ShowAll || a.AppointmentDate == today)
        );

        return appointments.ToList();
    }
}
