using HospitalManagement.Application.Exceptions;
using HospitalManagement.Application.Interfaces;
using MediatR;

namespace HospitalManagement.Application.Features.Appointment.Commands.ConfirmAppointment
{
    public class ConfirmAppointmentHandler(IUnitOfWork _unitOfWork) : IRequestHandler<ConfirmAppointmentCommand, bool>
    {
        public async Task<bool> Handle(ConfirmAppointmentCommand request, CancellationToken cancellationToken)
        {
            var appointment = await _unitOfWork.Repository<Domain.Entities.Appointment>().GetFirstOrDefaultAsync(a => a.Id == request.Id);
            if (appointment is null)
            {
                throw new NotFoundException("Appointment not found", 404);
            }
            appointment.ConfirmByAccountant(request.PaymentMethod);

            _unitOfWork.Repository<Domain.Entities.Appointment>().Update(appointment);
            
            return await _unitOfWork.SaveChangesAsync(cancellationToken) > 0;
        }
    }
}