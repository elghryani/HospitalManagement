namespace HospitalManagement.Application.Features.Appointment.Queries.GetReceptionAppointments;

public record ReceptionAppointmentListItem(
    int Id,
    string PatientName,
    string DoctorName,
    string DoctorSchedule,
    TimeSpan SlotStartTime,
    DateOnly AppointmentDate,
    string Status,
    bool IsPaid
);
