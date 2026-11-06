using FluentValidation;
using HospitalManagement.Application.Interfaces;

namespace HospitalManagement.Application.Features.Specialization.Commands.Create
{
    public class CreateSpecializationValidator: AbstractValidator<CreateSpecializationCommand>
    {

  


        public CreateSpecializationValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Name cannot exceed 100 characters.");
        }
    }
}
