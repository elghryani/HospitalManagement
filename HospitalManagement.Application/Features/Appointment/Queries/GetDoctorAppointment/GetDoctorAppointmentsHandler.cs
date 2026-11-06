using HospitalManagement.Application.Exceptions;
using HospitalManagement.Application.Interfaces;
using HospitalManagement.Domain.Enums;
using HospitalManagement.Application.Interfaces;
using MediatR;

namespace HospitalManagement.Application.Features.Appointment.Queries.GetDoctorAppointment;

public class GetDoctorAppointmentsHandler : IRequestHandler<GetDoctorAppointmentsQuery, List<DoctorAppointmentResponse>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserClaimsProvider _userClaimsProvider;

    public GetDoctorAppointmentsHandler(IUnitOfWork unitOfWork, IUserClaimsProvider userClaimsProvider)
    {
        _unitOfWork = unitOfWork;
        _userClaimsProvider = userClaimsProvider;
    }

    public async Task<List<DoctorAppointmentResponse>> Handle(GetDoctorAppointmentsQuery request, CancellationToken cancellationToken)
    {
        var profileId = _userClaimsProvider.GetProfileId();
        var userRole = _userClaimsProvider.GetUserRole();

        // التحقق من الصلاحيات
        if (userRole != enRole.Doctor.ToString())
        {
            throw new UnauthorizedException("You are not authorized to access this resource.", 403);
        }

        int doctorId = int.Parse(profileId);

        // جلب البيانات مع تطبيق الفلتر
        var appointments = await _unitOfWork.Repository<Domain.Entities.Appointment>().GetAllProjectedAsync(
            a => new DoctorAppointmentResponse(
                a.Id,
                a.Patient.User.Name,
                a.SlotStartTime,
                a.AppointmentDate,
                a.Status.ToString()
            ),
            // الشرط: الطبيب صاحب الحساب + استبعاد الملغي + الفلتر المرسل (إن وجد)
            a => a.DoctorId == doctorId && 
                 a.Status != enAppointmentStatus.Cancelled &&
                 (string.IsNullOrEmpty(request.Status) || a.Status == (enAppointmentStatus)Enum.Parse(typeof(enAppointmentStatus), request.Status))
        );

        return appointments.ToList();
    }
}