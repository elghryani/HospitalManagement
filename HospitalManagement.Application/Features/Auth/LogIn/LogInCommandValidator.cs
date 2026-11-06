using FluentValidation;

namespace HospitalManagement.Application.Features.Auth.LogIn
{
    public class LogInCommandValidator : AbstractValidator<LogInCommand>
    {
        public LogInCommandValidator() 
        {
            // Phone Number Validation with specific prefixes (Libya Networks)
            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required.")
                .Matches(@"^(091|092|093|094)\d{7}$")
                .WithMessage("Invalid phone number. It must start with (091, 092, 093, or 094) and contain exactly 10 digits.");

            // Password Validation
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.")
                .MinimumLength(6).WithMessage("Password must be at least 6 characters long.");
        }

    }
}
