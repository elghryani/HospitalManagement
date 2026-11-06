using HospitalManagement.Domain.Enums;
using MediatR;

namespace HospitalManagement.Application.Features.Appointments.Commands.CreateAppointment
{
    public record CreateAppointmentCommand(
        int PatientId,
        int DoctorId,
        DateOnly AppointmentDate,
        TimeSpan SlotStartTime,
        enPaymentMethod PaymentMethod
    ) : IRequest<int>;
}