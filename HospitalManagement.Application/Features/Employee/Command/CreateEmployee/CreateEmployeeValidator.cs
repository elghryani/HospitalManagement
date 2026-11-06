using FluentValidation;

namespace HospitalManagement.Application.Features.Employee.Command.CreateEmployee
{
    public class CreateEmployeeValidator : AbstractValidator<CreateEmployeeCommand>
    {
        public CreateEmployeeValidator() {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required");
            RuleFor(x => x.PhoneNumber).NotEmpty().WithMessage("Phone number is required");
            RuleFor(x => x.PhoneNumber).Matches(@"^(091|092|093|094)\d{7}$").WithMessage("Phone number must start with 091, 092, 093, or 094 and be exactly 10 digits long.");
            RuleFor(x => x.Password).NotEmpty().WithMessage("Password is required");
            RuleFor(x => x.Password).MinimumLength(6).WithMessage("Password must be at least 6 characters long.");
            RuleFor(x => x.DateOfBirth).LessThan(DateOnly.FromDateTime(DateTime.Now)).WithMessage("Date of birth must be in the past.");
            RuleFor(x => x.NationalityId).NotEmpty().WithMessage("Nationality is required");

        }
    }
}