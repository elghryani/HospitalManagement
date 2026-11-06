using System.Linq.Expressions;
using HospitalManagement.Application.Exceptions;
using HospitalManagement.Application.Interfaces;
using HospitalManagement.Domain.Enums;
using HospitalManagement.Application.Interfaces;
using MediatR;

namespace HospitalManagement.Application.Features.Appointment.Queries.GetAppointmentById;
public class AppointmentByIdHandlet : IRequestHandler<GetAppointmentByIdQuery, AppointmentResponse?>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserClaimsProvider _userClaimsProvider;
    public AppointmentByIdHandlet(IUnitOfWork unitOfWork, IUserClaimsProvider userClaimsProvider)
    {
        _unitOfWork = unitOfWork;
        _userClaimsProvider = userClaimsProvider;
    }
    public async Task<AppointmentResponse?> Handle(GetAppointmentByIdQuery request, CancellationToken cancellationToken)
    {

        var profileId = int.Parse(_userClaimsProvider.GetProfileId());
        var userRole = _userClaimsProvider.GetUserRole();

        Expression<Func<Domain.Entities.Appointment, bool>> filter = a => a.Id == request.AppointmentId;

        if (userRole == enRole.Patient.ToString())
        {
            filter = a => a.Id == request.AppointmentId && a.PatientId == profileId;
        }
        else if (userRole != enRole.Admin.ToString() &&
                 userRole != enRole.Accountant.ToString() &&
                 userRole != enRole.Receptionist.ToString())
        {
            throw new UnauthorizedException("You are not authorized to access this resource.", 403);
        }

        // 2. تنفيذ الاستعلام مرة واحدة باستخدام الـ Filter المحدد
        var appointment = await _unitOfWork.Repository<Domain.Entities.Appointment>()
            .GetProjectedAsync(filter,
                a => new AppointmentResponse(
                    a.Id,
                    a.Patient.User.Name,
                    a.Doctor.Employee.User.Name,
                    a.DoctorSchedule.Day.ToString(),
                    a.SlotStartTime,
                    a.AppointmentDate,
                    a.Status.ToString()
                ));

        if (appointment is null)
        {
            throw new NotFoundException(nameof(Domain.Entities.Appointment), request.AppointmentId);
        }

        return appointment;


    }
}