using HospitalManagement.Application.Exceptions;
using HospitalManagement.Application.Interfaces;
using HospitalManagement.Domain.Enums;
using HospitalManagement.Application.Interfaces;
using MediatR;

namespace HospitalManagement.Application.Features.Appointment.Queries.GetReceptionAppointments;

public class GetReceptionCheckInQueueHandler
    : IRequestHandler<GetReceptionCheckInQueueQuery, List<ReceptionAppointmentListItem>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserClaimsProvider _userClaimsProvider;

    public GetReceptionCheckInQueueHandler(
        IUnitOfWork unitOfWork,
        IUserClaimsProvider userClaimsProvider)
    {
        _unitOfWork = unitOfWork;
        _userClaimsProvider = userClaimsProvider;
    }

    public async Task<List<ReceptionAppointmentListItem>> Handle(
        GetReceptionCheckInQueueQuery request,
        CancellationToken cancellationToken)
    {
        if (_userClaimsProvider.GetUserRole() != enRole.Receptionist.ToString())
            throw new UnauthorizedException("You are not authorized to access this resource.", 403);

        var trimmedName = request.PatientName?.Trim();

        var appointments = await _unitOfWork.Repository<Domain.Entities.Appointment>().GetAllProjectedAsync(
            a => new ReceptionAppointmentListItem(
                a.Id,
                a.Patient!.User!.Name ?? "",
                a.Doctor!.Employee!.User!.Name ?? "",
                a.DoctorSchedule!.Day.ToString(),
                a.SlotStartTime,
                a.AppointmentDate,
                a.Status.ToString(),
                a.IsPaid
            ),
            a => a.IsPaid
                && a.Status == enAppointmentStatus.Confirmed
                && (string.IsNullOrWhiteSpace(trimmedName)
                    || (a.Patient!.User!.Name != null && a.Patient.User.Name.Contains(trimmedName)))
        );

        return appointments
            .OrderBy(x => x.AppointmentDate)
            .ThenBy(x => x.SlotStartTime)
            .ToList();
    }
}
