using HospitalManagement.Application.Exceptions;
using HospitalManagement.Application.Interfaces;
using MediatR;

namespace HospitalManagement.Application.Features.Appointment.Commands.CancelAppointment
{
    public class CancelAppointmentHandler(IUnitOfWork _unitOfWork) : IRequestHandler<CancelAppointmentCommand, bool>
    {
        public async Task<bool> Handle(CancelAppointmentCommand request, CancellationToken cancellationToken)
        {
            var appointment = await _unitOfWork.Repository<Domain.Entities.Appointment>().GetFirstOrDefaultAsync(a => a.Id == request.Id);

            if (appointment is null)
                throw new NotFoundException(nameof(Domain.Entities.Appointment), 404);

            appointment.Cancel();
            _unitOfWork.Repository<Domain.Entities.Appointment>().Update(appointment);

            return await _unitOfWork.SaveChangesAsync(cancellationToken) > 0;
        }
    }
}