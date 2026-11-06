using HospitalManagement.Application.Exceptions;
using HospitalManagement.Application.Interfaces;
using MediatR;

namespace HospitalManagement.Application.Features.Appointment.Commands.CompleteAppointment
{
    public class CompleteAppointmentHandler : IRequestHandler<CompleteAppointmentCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CompleteAppointmentHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(CompleteAppointmentCommand request, CancellationToken cancellationToken)
        {
            var appointment = await _unitOfWork.Repository<Domain.Entities.Appointment>()
                .GetFirstOrDefaultAsync(a => a.Id == request.Id);
            if (appointment is null)
            {
                throw new NotFoundException(nameof(Domain.Entities.Appointment), request.Id);
            }

            appointment.Complete();
            _unitOfWork.Repository<Domain.Entities.Appointment>().Update(appointment);
            return await _unitOfWork.SaveChangesAsync(cancellationToken) > 0;
        }
    }
}
