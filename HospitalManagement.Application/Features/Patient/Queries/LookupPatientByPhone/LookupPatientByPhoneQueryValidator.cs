using FluentValidation;

namespace HospitalManagement.Application.Features.Patient.Queries.LookupPatientByPhone
{
    public class LookupPatientByPhoneQueryValidator : AbstractValidator<LookupPatientByPhoneQuery>
    {
        public LookupPatientByPhoneQueryValidator()
        {
            RuleFor(x => x.Phone)
                .NotEmpty()
                .WithMessage("Phone number is required.")
                .Matches(@"^(091|092|093|094)\d{7}$")
                .WithMessage("Phone number must start with 091, 092, 093, or 094 and be exactly 10 digits long.");
        }
    }
}
