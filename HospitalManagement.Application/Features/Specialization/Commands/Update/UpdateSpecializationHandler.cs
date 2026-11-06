using HospitalManagement.Application.Exceptions;
using HospitalManagement.Application.Interfaces;
using MediatR;

namespace HospitalManagement.Application.Features.Specialization.Commands.Update
{
    public class UpdateSpecializationHandler(IUnitOfWork _unitOfWork) : IRequestHandler<UpdateSpecializationCommand, Unit>
    {
        
      

        public async Task<Unit> Handle(UpdateSpecializationCommand request, CancellationToken cancellationToken)
        {
            var specialization = await _unitOfWork.Repository<Domain.Entities.Specialization >()
                .GetByIdAsync(request.Id);

            if(specialization is null) 
                throw new NotFoundException(nameof(Domain.Entities.Specialization), request.Id);

            specialization.Update(request.Name);
            

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
