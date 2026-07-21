using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.Domain.ValueObjects
{
    public class GuardianInfo
    {
        public string? GuardianName { get; set; }
        public string? GuardianPhone { get; set; }
        public string? GuardianRelationship { get; set; }
        
        public bool IsRequired(DateTime dateOfBirth)
        {
            var age = DateTime.UtcNow.Year - dateOfBirth.Year;
            if (DateTime.UtcNow.DayOfYear < dateOfBirth.DayOfYear)
                age--;
            
            return age < 18;
        }
        
        public bool IsValid()
        {
            return !string.IsNullOrEmpty(GuardianName) && 
                   !string.IsNullOrEmpty(GuardianPhone) && 
                   !string.IsNullOrEmpty(GuardianRelationship);
        }
    }
}
