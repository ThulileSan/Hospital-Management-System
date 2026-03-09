namespace HospitalManagement.Application.DTOs.Patients
{
    public class PatientSearchDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? SearchTerm { get; set; } // General search across name, phone, email
    }
}
