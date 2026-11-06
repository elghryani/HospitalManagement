using HospitalManagement.Application.Exceptions;
using HospitalManagement.Application.Features.Doctor.Queries.GetDoctorById;
using HospitalManagement.Application.Interfaces;
using MediatR;

namespace HospitalManagement.Application.Features.Doctor.Queries.GetById
{
    // ???? ???? IMapper ????? ??? Repository
    public class GetDoctorByIdHandler(IUnitOfWork _unitOfWork)
        : IRequestHandler<GetDoctorByIdQuery, DoctorResponse?>
    {
        public async Task<DoctorResponse?> Handle(GetDoctorByIdQuery request, CancellationToken cancellationToken)
        {
            var doctor = await _unitOfWork.Repository<HospitalManagement.Domain.Entities.Doctor>()
                .GetProjectedAsync(s => s.Id == request.DoctorId,
                s => new DoctorResponse(
                    s.Id,
                    s.Employee.User.Name,
                    s.Employee.User.PhoneNumber,
                    s.Employee.User.DateOfBirth,
                    s.Employee.User.Nationality.Name,
                    s.Specialization.Name,
                    s.Employee.HireDate,
                    s.ConsultationFee,
                    s.DoctorSchedules.Select(s =>
                    new DoctorScheduleResponse(s.Day.ToString(),
                    s.StartTime,
                    s.EndTime,
                    s.SlotDurationInMinutes))
                    .ToList()
                    ));


            if (doctor == null) 
            {
                throw new NotFoundException($"{request.DoctorId}", 404);
            }
            
                return doctor;
            
        }
    }
}