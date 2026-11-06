namespace HospitalManagement.Application.Features.Appointment.Queries.GetDoctorAppointment;

public record DoctorAppointmentResponse(
    int Id,
    string PatientName,
    TimeSpan SlotStartTime,
    DateOnly AppointmentDate,
    string Status
);

