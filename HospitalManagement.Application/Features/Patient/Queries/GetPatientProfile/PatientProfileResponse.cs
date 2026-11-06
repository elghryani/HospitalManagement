namespace HospitalManagement.Application.Features.Patient.Queries.GetPatientProfile
{
    public record PatientProfileResponse(
    int Id,
    string Name,
    string PhoneNumber,
    DateOnly DateOfBirth,
    string Nationality
);
}
