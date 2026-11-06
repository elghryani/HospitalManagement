namespace HospitalManagement.Application.Features.Appointment.Queries.GetPendingPaymentsQuery;

public record AccountantAppointmentsResponse(
    int Id,
    string PatientName,
    string DoctorName,
    string DoctorSchedule,
    TimeSpan SlotStartTime,
    DateOnly AppointmentDate,
    string Status
);
