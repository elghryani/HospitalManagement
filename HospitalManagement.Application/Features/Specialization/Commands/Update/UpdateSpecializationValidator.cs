using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagement.Application.Features.Specialization.Commands.Update
{
    public class UpdateSpecializationValidator : AbstractValidator<UpdateSpecializationCommand>
    {
        public UpdateSpecializationValidator() 
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Id must be greater than 0.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Specialization name cannot be empty.")
                .MaximumLength(100).WithMessage("Specialization name cannot exceed 100 characters.");
        }
    }
}
