using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagement.Application.Features.Auth
{
    public class RegisterPatientCommandValidator : AbstractValidator<RegisterPatientCommand>
    {
        public RegisterPatientCommandValidator() 
        {
            // Name Validation
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Name cannot exceed 100 characters.");

            // Phone Number Validation with specific prefixes (Libya Networks)
            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required.")
                .Matches(@"^(091|092|093|094)\d{7}$")
                .WithMessage("Invalid phone number. It must start with (091, 092, 093, or 094) and contain exactly 10 digits.");

            // Password Validation
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.")
                .MinimumLength(6).WithMessage("Password must be at least 6 characters long.");

         

            // Nationality Validation
            RuleFor(x => x.NationalityId)
                .GreaterThan((short)0).WithMessage("Nationality selection is required.");
        }

      
    }
}
