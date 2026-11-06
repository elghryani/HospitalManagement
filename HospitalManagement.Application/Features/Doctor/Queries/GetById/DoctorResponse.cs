using HospitalManagement.Domain.Enums;

public record DoctorResponse(
    int Id,
    string Name,
    string PhoneNumber,
    DateOnly DateOfBirth,
    string NationalityName,
    string SpecializationName,
    DateTime HireDate,
    decimal ConsultationFee,
    List<DoctorScheduleResponse> Schedules // تغيير هنا ليشمل التفاصيل
);

public record DoctorScheduleResponse(
    string Day,
    TimeSpan StartTime,
    TimeSpan EndTime,
    short SlotDurationInMinutes
);