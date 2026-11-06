using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Enums;
using HospitalManagement.Application.Interfaces;
using HospitalManagement.Domain;
using MediatR;

namespace HospitalManagement.Application.Features.Doctor.Commands.Create
{
    public class CreateDoctorCommandHandler(
        IUnitOfWork _unitOfWork,
        IPasswordHasher _passwordHasher) : IRequestHandler<CreateDoctorCommand, int>
    {
      

        public async Task<int> Handle(CreateDoctorCommand request, CancellationToken cancellationToken)
        {
            var user = User.Create(
                request.Name,
                request.PhoneName,
                _passwordHasher.Hash(request.Password),
                request.DateOfBirth,
                request.NationalityId,
                (int)enRole.Doctor);

             await _unitOfWork.Repository<User>().AddAsync(user);

            var employee = Domain.Entities.Employee.Create(user,DateTime.UtcNow,(int)enEmployeeType.Doctor);

             await _unitOfWork.Repository<Domain.Entities.Employee>().AddAsync(employee);

            var doctor = HospitalManagement.Domain.Entities.Doctor.Create(employee, request.ConsultationFee, request.SpecializationId);

             await _unitOfWork.Repository<HospitalManagement.Domain.Entities.Doctor>().AddAsync(doctor);

            foreach (var s in request.Schedules) 
            {
                doctor.AddWorkSchedule(s.Day,s.StartTime,s.EndTime,s.SlotDuration,s.BreakStart,s.BreakDuration);
            }

             await _unitOfWork.Repository<HospitalManagement.Domain.Entities.Doctor>().AddAsync(doctor);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return user.Id;
        }

        
    }
}
