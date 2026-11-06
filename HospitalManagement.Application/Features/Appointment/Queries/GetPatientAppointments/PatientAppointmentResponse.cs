namespace HospitalManagement.Application.Features.Appointment.Queries.GetPatientAppointments;

public record PatientAppointmentResponse(
    int Id,
    string DoctorName,
    TimeSpan SlotStartTime,
    DateOnly AppointmentDate,
    string Status,
    bool IsPaid);
