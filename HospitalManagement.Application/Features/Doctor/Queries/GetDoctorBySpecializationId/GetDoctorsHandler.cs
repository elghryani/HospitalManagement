using HospitalManagement.Application.Interfaces;
using MediatR;

namespace HospitalManagement.Application.Features.Doctor.Queries.GetDoctorBySpecializationId
{
    public class GetDoctorsHandler(IUnitOfWork _unitOfWork)
        : IRequestHandler<GetDoctorsQuery, List<GetDoctorsResponse>>
    {
        public async Task<List<GetDoctorsResponse>> Handle(GetDoctorsQuery request, CancellationToken cancellationToken)
        {
            // ??????? ?????? ?????? ?? ????? ?????
            var doctors = await _unitOfWork.Repository<Domain.Entities.Doctor>().GetAllProjectedAsync(             
                // 1. ?????? (Projection): ????? ??? ????????
                d => new GetDoctorsResponse(
                    d.Id,
                    d.Employee.User.Name,
                    d.ConsultationFee,
                    d.DoctorSchedules.Select(s => new DayScheduleResponse(
                        s.Day.ToString(),
                        s.StartTime.ToString(@"hh\:mm"), 
                        s.EndTime.ToString(@"hh\:mm")
                    )).ToList(),
                    d.SpecializationId,
                    d.Specialization != null ? d.Specialization.Name : string.Empty
                ), 
                
                // 2. ?????? ?????:
                // ??? ??? ?????? 0 ?? null (??? ?????? ?? ??? Query) ???? ??? ??????
                // ???? ???? ??????? ????? ??? ??? ID ??????
                d => (request.SpecializationId == null || request.SpecializationId == 0) 
                     || d.SpecializationId == request.SpecializationId
            );

            return doctors.ToList();
        }
    }
}