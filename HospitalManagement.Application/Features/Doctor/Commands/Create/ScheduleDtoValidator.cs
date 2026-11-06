using FluentValidation;

public class ScheduleDtoValidator : AbstractValidator<ScheduleDto>
{
    public ScheduleDtoValidator()
    {
        RuleFor(x => x.StartTime)
            .NotEmpty().WithMessage("Start time is required.");

        RuleFor(x => x.EndTime)
            .NotEmpty().WithMessage("End time is required.")
            .GreaterThan(x => x.StartTime).WithMessage("End time must be after the start time.");

        RuleFor(x => x.SlotDuration)
            .InclusiveBetween((short)10, (short)120)
            .WithMessage("Slot duration must be between 10 and 120 minutes.");

        RuleFor(x => x.BreakDuration)
     .NotEmpty()
     .Must((dto, duration) =>
     {
         // تحويل الـ int (عدد الدقائق) إلى TimeSpan وقت الحساب
         var breakDurationSpan = TimeSpan.FromMinutes(duration);

         // الآن عملية الجمع ستعمل بشكل سليم
         return dto.BreakStart.Add(breakDurationSpan) <= dto.EndTime;
     })
     .WithMessage("Break duration exceeds the end of working hours.");

    }
}