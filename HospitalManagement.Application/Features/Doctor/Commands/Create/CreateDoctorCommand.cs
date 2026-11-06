using HospitalManagement.Domain.Enums;
using MediatR;

public record CreateDoctorCommand(
    string Name,
    string PhoneName,
    string Password,
    DateOnly DateOfBirth,
    short NationalityId,
    decimal ConsultationFee,
    short SpecializationId,
    List<ScheduleDto> Schedules
) : IRequest<int>;

public record ScheduleDto(
    enDayOfWeek Day,
    TimeSpan StartTime,
    TimeSpan EndTime,
    short SlotDuration,
    TimeSpan BreakStart,
    int BreakDuration);