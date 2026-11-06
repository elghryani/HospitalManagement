using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagement.Application.Features.Patient.Command.Update
{
    public class UpdatePatientCommandValidator : AbstractValidator<UpdatePatientCommand>
    {
        public UpdatePatientCommandValidator() {
            RuleFor(p => p.Name).NotEmpty().WithMessage("Name is required");
            RuleFor(p => p.PhoneNumber).NotEmpty().WithMessage("Phone number is required");
            RuleFor(p => p.PhoneNumber).Matches(@"^(091|092|093|094)\d{7}$").WithMessage("Phone number must start with 091, 092, 093, or 094 and be exactly 10 digits long.");
            RuleFor(p => p.DateOfBirth).NotEmpty().WithMessage("Date of birth is required");
            
        }
    }
}
