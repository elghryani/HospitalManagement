using HospitalManagement.Domain.Enums;

namespace HospitalManagement.Domain.Entities
{
    public sealed class Appointment
    {
        public int Id { get; private set; }
        public int PatientId { get; private set; }
        public int DoctorId { get; private set; }
        public int DoctorScheduleId { get; private set; }
        public TimeSpan SlotStartTime { get; private set; }
        public DateOnly AppointmentDate { get; private set; }
        public enAppointmentStatus Status { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public enPaymentMethod? PaymentMethod { get; private set; }
        public DateTime? PaidAt { get; private set; }
        public bool IsPaid { get; private set; }

        public DoctorSchedule? DoctorSchedule { get; private set; }
        public Patient? Patient { get; private set; }
        public Doctor? Doctor { get; private set; }

        private Appointment() { }

        private Appointment(int patientId, int doctorId, int doctorScheduleId, DateOnly appointmentDate, TimeSpan slotStartTime, enAppointmentStatus status, enPaymentMethod paymentMethod)
        {
            PatientId = patientId;
            DoctorId = doctorId;
            DoctorScheduleId = doctorScheduleId;
            AppointmentDate = appointmentDate; 
            SlotStartTime = slotStartTime;
            Status = status;
            CreatedAt = DateTime.Now;
            PaymentMethod = paymentMethod;

         
            if (paymentMethod == enPaymentMethod.CreditCard)
            {
                IsPaid = true;
                PaidAt = DateTime.Now;
            }
        }

        private static bool Validate(DateOnly appointmentDate)
        {
            return (appointmentDate >= DateOnly.FromDateTime(DateTime.Now));
        }

        public static Appointment Create(int patientId, int doctorId, int doctorScheduleId, DateOnly appointmentDate, TimeSpan slotStartTime , enPaymentMethod paymentMethod)
        {
            if (!Validate(appointmentDate))
                throw new Exception("Appointment date must be in the future.");

            var initialStatus = (paymentMethod == enPaymentMethod.CreditCard)
                                ? enAppointmentStatus.Confirmed
                                : enAppointmentStatus.Pending;

            return new Appointment(patientId, doctorId, doctorScheduleId, appointmentDate, slotStartTime,initialStatus, paymentMethod);
        }

     

        public void ConfirmByAccountant(enPaymentMethod paymentMethod)
        {
            if (Status != enAppointmentStatus.Pending)
                throw new Exception("Only pending appointments can be confirmed.");

            PaymentMethod = paymentMethod;
            Status = enAppointmentStatus.Confirmed;
            IsPaid = true;
            PaidAt = DateTime.Now; 
        }

        public void CheckIn()
        {
            if (Status != enAppointmentStatus.Confirmed)
                throw new Exception("Only confirmed appointments can be checked in.");
                
            Status = enAppointmentStatus.CheckedIn;
        }

        public void InProgress()
        {
            if (Status != enAppointmentStatus.CheckedIn)
                throw new Exception("Only checked-in appointments can be in progress.");
            Status = enAppointmentStatus.InProgress;
        }

        public void Complete()
        {
            if (Status != enAppointmentStatus.CheckedIn && Status != enAppointmentStatus.InProgress)
                throw new Exception("Only checked-in or in-progress appointments can be completed.");
            Status = enAppointmentStatus.Completed;
        }

        public void Cancel()
        {
            if (Status == enAppointmentStatus.Cancelled)
                throw new Exception("Appointment is already cancelled.");
            if (Status == enAppointmentStatus.Completed)
                throw new Exception("Completed appointments cannot be cancelled.");

            Status = enAppointmentStatus.Cancelled;
        }

        public void MarkNoShow()
        {
            if(DateTime.UtcNow < DateTime.Today.Add(SlotStartTime).AddMinutes(15))
                return;

            if (Status == enAppointmentStatus.Confirmed || Status == enAppointmentStatus.Pending )
            Status = enAppointmentStatus.NoShow;
               
        }

        public void CancelDueToLatePayment()
        {
            if (Status == enAppointmentStatus.Pending && DateTime.Now >= DateTime.Today.Add(SlotStartTime).AddMinutes(-10))
            {
                Status = enAppointmentStatus.Cancelled;
            }
        }

        public void Refund()
        {
            if (!IsPaid)
                throw new Exception("Only paid appointments can be refunded.");

            IsPaid = false;
            PaidAt = null;
            Status = enAppointmentStatus.Cancelled;
        }


    }
}