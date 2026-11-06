using HospitalManagement.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HospitalManagement.Domain.Entities
{
    public sealed class DoctorSchedule
    {
        // --- الخصائص (Properties) ---
        public int Id { get; private set; }
        public int DoctorId { get; private set; }
        public enDayOfWeek Day { get; private set; }
        public TimeSpan StartTime { get; private set; }
        public TimeSpan EndTime { get; private set; }
        public short SlotDurationInMinutes { get; private set; }
        public TimeSpan BreakStartTime { get; private set; }
        public int BreakDurationInMinutes { get; private set; }

        // العلاقة مع المواعيد (لأغراض الـ Entity Framework)
        public ICollection<Appointment> Appointments { get; private set; } = new HashSet<Appointment>();
        public Doctor? Doctor { get; private set; }

        // Constructor خاص للـ EF
        private DoctorSchedule() { }

        // --- Factory Method لإنشاء الكائن ببيانات صحيحة ---
        public static DoctorSchedule Create(enDayOfWeek day, TimeSpan startTime, TimeSpan endTime,
            short slotDurationInMinutes, TimeSpan breakStartTime, int breakDurationInMinutes)
        {
            var schedule = new DoctorSchedule
            {
                Day = day,
                StartTime = startTime,
                EndTime = endTime,
                SlotDurationInMinutes = slotDurationInMinutes,
                BreakStartTime = breakStartTime,
                BreakDurationInMinutes = breakDurationInMinutes
            };

            schedule.Validate();
            return schedule;
        }

        // --- ميثود التحقق (Validation) ---
        private void Validate()
        {
            if (StartTime >= EndTime)
                throw new InvalidOperationException("وقت البدء يجب أن يكون قبل وقت الانتهاء.");

            if (SlotDurationInMinutes <= 0)
                throw new InvalidOperationException("مدة الكشف يجب أن تكون قيمة موجبة.");

            var breakEndTime = BreakStartTime.Add(TimeSpan.FromMinutes(BreakDurationInMinutes));
            if (BreakStartTime < StartTime || breakEndTime > EndTime)
                throw new InvalidOperationException("وقت الاستراحة يجب أن يكون ضمن ساعات العمل الرسمية.");
        }
        public List<DateTime> GenerateAvailableSlots(DateOnly requestedDate, List<TimeSpan> existingAppointmentStarts)
        {
            var slots = new List<DateTime>();

            // 1. تحويل الوقت لنقطة بداية ونهاية كاملة
            var startDateTime = requestedDate.ToDateTime(TimeOnly.FromTimeSpan(StartTime));
            var endDateTime = requestedDate.ToDateTime(TimeOnly.FromTimeSpan(EndTime));
            var breakStartDateTime = requestedDate.ToDateTime(TimeOnly.FromTimeSpan(BreakStartTime));
            var breakEndDateTime = breakStartDateTime.AddMinutes(BreakDurationInMinutes);

            var currentSlotStart = startDateTime;
            Console.WriteLine(currentSlotStart);    


            // 2. البدء بتوليد الـ Slots
            while (currentSlotStart.AddMinutes(SlotDurationInMinutes) <= endDateTime)
            {
                var currentSlotEnd = currentSlotStart.AddMinutes(SlotDurationInMinutes);

                // أ- فحص هل الوقت في المستقبل؟ (لمنع حجز ساعات مضت من اليوم الحالي)
                bool isFuture = currentSlotStart > DateTime.UtcNow;

                // ب- فحص هل يتداخل مع وقت الاستراحة؟
                bool isDuringBreak = currentSlotStart < breakEndDateTime && currentSlotEnd > breakStartDateTime;

                // ج- فحص هل هو محجوز مسبقاً؟
                // بما أننا جلبنا الأوقات "النشطة فقط" من الـ Repository، فالفحص هنا أصبح بسيطاً جداً وسريعاً
                bool isAlreadyBooked = existingAppointmentStarts.Any(startTime =>
                    startTime == currentSlotStart.TimeOfDay);

                // 3. الإضافة للقائمة إذا استوفى الشروط
                if (isFuture && !isDuringBreak && !isAlreadyBooked)
                {
                    slots.Add(currentSlotStart);
                }

                // الانتقال للفترة التالية
                currentSlotStart = currentSlotEnd;
            }

            return slots;
        }
    }
}