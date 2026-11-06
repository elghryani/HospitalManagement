namespace HospitalManagement.Application.Features.Doctor.Queries.GetAvailableDaysQuery;

public record AvailableDayResponse(
    string Data,
    string DayName,
    string WorkHours,
    int SlotDuration
);