using HospitalManagement.Application.Exceptions;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Application.Interfaces;
using MediatR;

namespace HospitalManagement.Application.Features.Doctor.Queries.GetAvailableDaysQuery
{
    public class GetAvailableDaysQueryHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetAvailableDaysQuery, List<AvailableDayResponse>>
    {
        public async Task<List<AvailableDayResponse>> Handle(GetAvailableDaysQuery request, CancellationToken cancellationToken)
        {
            var schedules = await _unitOfWork.Repository<DoctorSchedule>()
                .GetAllProjectedAsync(
                    s => s,
                    s => s.DoctorId == request.DoctorId
                );

            if (!schedules.Any())
            {
                var doctorExists = await _unitOfWork.Repository<Domain.Entities.Doctor>().GetByIdAsync(request.DoctorId);
                if (doctorExists == null) throw new NotFoundException(nameof(Domain.Entities.Doctor), request.DoctorId);

                return new List<AvailableDayResponse>();
            }

            return GenerateUpcomingDates(schedules.ToList(), 2);
        }

        private List<AvailableDayResponse> GenerateUpcomingDates(List<DoctorSchedule> schedules, int numberOfWeeks)
        {
            var upcomingDates = new List<AvailableDayResponse>();
            var currentDate = DateTime.Now;

            foreach (var schedule in schedules)
            {
                if (Enum.TryParse<Domain.Enums.enDayOfWeek>(schedule.Day.ToString(), true, out var targetDay))
                {
                    for (int i = 0; i < (numberOfWeeks * 7); i++)
                    {
                        var date = currentDate.AddDays(i);
                        if (date.DayOfWeek == (DayOfWeek)targetDay)
                        {
                            upcomingDates.Add(new AvailableDayResponse
                            (
                                date.ToString("yyyy-MM-dd"),
                                date.DayOfWeek.ToString(),
                                $"{DateTime.Today.Add(schedule.StartTime):HH:mm} - {DateTime.Today.Add(schedule.EndTime):HH:mm}",
                                schedule.SlotDurationInMinutes
                            ));
                        }
                    }
                }
            }
            return upcomingDates;
        }
    }
}