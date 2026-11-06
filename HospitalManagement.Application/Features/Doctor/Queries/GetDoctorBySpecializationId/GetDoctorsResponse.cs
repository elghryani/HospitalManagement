namespace HospitalManagement.Application.Features.Doctor.Queries.GetDoctorBySpecializationId
{
    public record GetDoctorsResponse(
     int DoctorId,
     string Name,
     decimal ConsultationFee,
     List<DayScheduleResponse> AvailableDays,
     short SpecializationId,
     string SpecializationName
 );

    public record DayScheduleResponse(
        string Day,
        string StartTime, // وقت البداية
        string EndTime    // وقت النهاية
    );


}
