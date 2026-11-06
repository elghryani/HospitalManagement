using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagement.Application.Features.Doctor.Commands.Create
{
    public class CreateDoctorCommandValidator : AbstractValidator<CreateDoctorCommand>
    {
        public CreateDoctorCommandValidator() 
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Name cannot exceed 100 characters.");


            RuleFor(x => x.PhoneName)
                .NotEmpty().WithMessage("Phone number is required.")
                .Matches(@"^(091|092|093|094)\d{7}$")
                .WithMessage("Phone number must start with 091, 092, 093, or 094 and be exactly 10 digits long.");
            
            
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.")
                .MinimumLength(6).WithMessage("Password must be at least 6 characters long.");

            RuleFor(x => x.DateOfBirth)
                .LessThan(DateOnly.FromDateTime(DateTime.Today))
                .WithMessage("Date of birth must be before today.");


            RuleFor(x => x.NationalityId)
                .GreaterThan((short)0).WithMessage("Please select a valid nationality.");



            RuleFor(x => x.ConsultationFee)
                .GreaterThanOrEqualTo(0).WithMessage("Consultation fee cannot be negative.");


           
            RuleFor(x => x.SpecializationId).GreaterThan((short)0);

            // التحقق من قائمة المواعيد
            RuleFor(x => x.Schedules)
                .NotEmpty().WithMessage("At least one schedule is required.")
                .Must(s => s.Count <= 7).WithMessage("Cannot have more than 7 schedules (one for each day).");

            // استخدام RuleForEach للتحقق من كل موعد على حدة
            RuleForEach(x => x.Schedules).SetValidator(new ScheduleDtoValidator());
        }
    }

    // Validator فرعي خاص بـ ScheduleDto
    public class ScheduleDtoValidator : AbstractValidator<ScheduleDto>
    {
        public ScheduleDtoValidator()
        {
            RuleFor(x => x.StartTime).NotEmpty();
            RuleFor(x => x.EndTime).NotEmpty();

            // التأكد أن وقت النهاية بعد البداية
            RuleFor(x => x.EndTime)
                .GreaterThan(x => x.StartTime)
                .WithMessage("End time must be after start time.");

            RuleFor(x => x.SlotDuration)
                .InclusiveBetween((short)5, (short)120)
                .WithMessage("Slot duration must be between 5 and 120 minutes.");

            // التحقق من الاستراحة
            RuleFor(x => x.BreakStart)
                .Must((dto, breakStart) => breakStart >= dto.StartTime && breakStart < dto.EndTime)
                .WithMessage("Break must start within the working hours.");

            RuleFor(x => x.BreakDuration)
                .NotEmpty()
                .Must((dto, duration) =>
                {
                    // نحول الدقائق (int) إلى TimeSpan لنتمكن من جمعها مع وقت البداية
                    var breakDurationSpan = TimeSpan.FromMinutes(duration);

                    // نجمع وقت بداية الاستراحة + مدتها ونقارنها بنهاية الدوام
                    return dto.BreakStart.Add(breakDurationSpan) <= dto.EndTime;
                })
                .WithMessage("Break duration exceeds the end of working hours.");
        }
    }

}
