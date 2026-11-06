using HospitalManagement.Application.Exceptions;
using HospitalManagement.Application.Interfaces;
using HospitalManagement.Domain.Enums;
using HospitalManagement.Application.Interfaces;
using MediatR;

namespace HospitalManagement.Application.Features.Appointment.Queries.GetPatientAppointments;

public class GetPatientAppointmentsHandler : IRequestHandler<GetPatientAppointmentsQuery, List<PatientAppointmentResponse>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserClaimsProvider _userClaimsProvider;

    public GetPatientAppointmentsHandler(IUnitOfWork unitOfWork, IUserClaimsProvider userClaimsProvider)
    {
        _unitOfWork = unitOfWork;
        _userClaimsProvider = userClaimsProvider;
    }

    public async Task<List<PatientAppointmentResponse>> Handle(GetPatientAppointmentsQuery request, CancellationToken cancellationToken)
    {
        if (_userClaimsProvider.GetUserRole() != enRole.Patient.ToString())
        {
            throw new UnauthorizedException("You are not authorized to access this resource.", 403);
        }

        var profileId = _userClaimsProvider.GetProfileId();
        if (string.IsNullOrWhiteSpace(profileId))
        {
            throw new UnauthorizedException("You are not authorized to access this resource.", 403);
        }

        var patientId = int.Parse(profileId);

        var appointments = await _unitOfWork.Repository<Domain.Entities.Appointment>().GetAllProjectedAsync(
            a => new PatientAppointmentResponse(
                a.Id,
                a.Doctor!.Employee!.User!.Name,
                a.SlotStartTime,
                a.AppointmentDate,
                a.Status.ToString(),
                a.IsPaid),
            a => a.PatientId == patientId);

        return appointments
            .OrderByDescending(x => x.AppointmentDate)
            .ThenByDescending(x => x.SlotStartTime)
            .ToList();
    }
}
