namespace HospitalManagement.Application.Features.Patient.Queries.LookupPatientByPhone
{
    public record LookupPatientByPhoneResponse(int PatientId, string Name, string PhoneNumber);
}
