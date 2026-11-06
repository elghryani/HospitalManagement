using HospitalManagement.Application.Interfaces;
using HospitalManagement.Domain.Entities;
using MediatR;
using HospitalManagement.Application.Exceptions;
using HospitalManagement.Domain.Enums;
using HospitalManagement.Application.Features.Appointments.Commands.CreateAppointment;
using HospitalManagement.Application.Interfaces;

namespace HospitalManagement.Application.Features.Appointment.Commands.Create
{
    public class CreateAppointmentCommandHandler(IUnitOfWork _unitOfWork, IUserClaimsProvider _userClaimsProvider) : IRequestHandler<CreateAppointmentCommand, int>
    {

        public async Task<int> Handle(CreateAppointmentCommand request, CancellationToken cancellationToken)
        {

            var userId = _userClaimsProvider.GetUserId();
            var userRole = _userClaimsProvider.GetUserRole();
            var profile = _userClaimsProvider.GetProfileId();

            // 1. تحديد هوية المريض بناءً على الدور
            int patientId;
            if (userRole == enRole.Patient.ToString())
            {
                patientId = int.Parse(profile);
            }
            else if (userRole == enRole.Receptionist.ToString())
            {
                patientId = request.PatientId;
            }
            else
            {
                throw new UnauthorizedException("You are not authorized to create an appointment for another patient.", 403);
            }

            // 2. جلب بيانات الطبيب والجدول (المنطق المشترك)
            var doctor = await _unitOfWork.Repository<Domain.Entities.Doctor>().GetByIdAsync(request.DoctorId);
            if (doctor is null)
                throw new NotFoundException(nameof(Domain.Entities.Doctor), request.DoctorId);

            var day = (enDayOfWeek)request.AppointmentDate.DayOfWeek;
            var doctorSchedule = await _unitOfWork.Repository<DoctorSchedule>()
                .GetFirstOrDefaultAsync(s => s.DoctorId == request.DoctorId && s.Day == day);

            if (doctorSchedule is null)
                throw new NotFoundException($"Doctor does not work on {day}", 404);

            // 3. التحقق من ساعات العمل
            if (request.SlotStartTime < doctorSchedule.StartTime || request.SlotStartTime >= doctorSchedule.EndTime)
            {
                throw new BadRequestException($"Outside working hours. Doctor works from {doctorSchedule.StartTime} to {doctorSchedule.EndTime}", 400);
            }

            var isAlreadyBooked = await _unitOfWork.Repository<Domain.Entities.Appointment>().AnyAsync(a =>
                a.DoctorId == request.DoctorId &&
                a.AppointmentDate == request.AppointmentDate &&
                a.SlotStartTime == request.SlotStartTime &&
                a.Status != enAppointmentStatus.Cancelled &&
                a.Status != enAppointmentStatus.NoShow);

            if (isAlreadyBooked)
                throw new BadRequestException("This slot is already booked", 400);

            var appointment = Domain.Entities.Appointment.Create(
                patientId,
                request.DoctorId,
                doctorSchedule.Id,
                request.AppointmentDate,
                request.SlotStartTime,
                request.PaymentMethod
            );

            // 6. الحفظ
            await _unitOfWork.Repository<Domain.Entities.Appointment>().AddAsync(appointment);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return appointment.Id;




        }
    }
}