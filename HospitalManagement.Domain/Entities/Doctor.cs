using HospitalManagement.Domain.Enums;

namespace HospitalManagement.Domain.Entities
{
    public sealed class Doctor
    {
        public int Id { get; private set; }
        public decimal ConsultationFee { get; private set; }
        public int EmployeeId { get; private set; }
        public short SpecializationId { get; private set; }

        // 2. استخدام Backing Fields للمجموعات لضمان الـ Encapsulation
        // هذا يمنع أي كود خارجي من عمل .Add() مباشرة للقائمة
        private readonly List<DoctorSchedule> _doctorSchedules = new();
        private readonly List<Appointment> _appointments = new();

        // 3. Navigation Properties (ReadOnly للقراء فقط)
        public Employee? Employee { get; private set; }
        public Specialization? Specialization { get; private set; }
        public IReadOnlyCollection<DoctorSchedule> DoctorSchedules => _doctorSchedules.AsReadOnly();
        public IReadOnlyCollection<Appointment> Appointments => _appointments.AsReadOnly();

        // 4. Constructors
        private Doctor() { } // مطلوب من قبل EF Core

        private Doctor(Employee employee, decimal consultationFee, short specializationId)
        {
            Employee = employee;
            ConsultationFee = consultationFee;
            SpecializationId = specializationId;
            // يمكن إضافة منطق هنا للتأكد من أن الموظف لديه صلاحية "دكتور"

        }

        // 5. Factory Method لإنشاء الكائن
        public static Doctor Create(Employee employee, decimal consultationFee, short specializationId)
        {
            // التحقق من المدخلات الأساسية
            if (employee == null) throw new ArgumentNullException(nameof(employee));
            if (specializationId <= 0) throw new ArgumentException("Invalid Specialization");
            if(consultationFee < 0) throw new ArgumentException("Consultation fee cannot be negative");
            return new Doctor(employee, consultationFee, specializationId);
        }

        // 6. منطق الأعمال (Domain Logic) - إضافة جدول مواعيد
        public void AddWorkSchedule(enDayOfWeek day, TimeSpan startTime, TimeSpan endTime, short slotDuration, TimeSpan breakStart, int breakDuration)
        {
            // التأكد من عدم تكرار نفس اليوم للدكتور
            if (_doctorSchedules.Any(s => s.Day == day))
            {
                throw new InvalidOperationException($"Schedule for {day} already exists for this doctor.");
            }

            // إنشاء الجدول باستخدام الـ Factory Method الخاصة به
            var schedule = DoctorSchedule.Create(day, startTime, endTime, slotDuration, breakStart, breakDuration);

            _doctorSchedules.Add(schedule);
        }

        // ميثود لمسح كل المواعيد القديمة وإضافة جديدة (إذا كنت تريد تحديث الجدول بالكامل)
        public void UpdateFullSchedule(List<DoctorSchedule> newSchedules)
        {
            _doctorSchedules.Clear();
            foreach (var schedule in newSchedules)
            {
                _doctorSchedules.Add(schedule);
            }
        }
    }
}