using MediatR;

namespace HospitalManagement.Application.Features.Appointment.Queries.GetAppointmentById;

    public record AppointmentResponse(
        int AppointmentId,
        string PatientName,
        string DoctorName,
        string DoctorSchedule,
        TimeSpan SlotStartTime,
        DateOnly AppointmentDate,
        string Status
    ):IRequest<AppointmentResponse?>;
       