using MediatR;

namespace HospitalManagement.Application.Features.Patient.Command.Update;

public record UpdatePatientCommand(
    string Name,
    string PhoneNumber,
    DateOnly DateOfBirth) : IRequest<bool>;
