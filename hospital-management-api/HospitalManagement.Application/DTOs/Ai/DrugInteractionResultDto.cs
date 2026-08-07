namespace HospitalManagement.Application.DTOs.Ai
{
    public class DrugInteractionResultDto
    {
        public string OverallRisk { get; set; } = "Unknown";
        public string Summary { get; set; } = string.Empty;
        public List<InteractionWarningDto> Warnings { get; set; } = new();
        public List<string> ProposedMedications { get; set; } = new();
        public List<string> ExistingMedications { get; set; } = new();
        public bool Success { get; set; }
        public string? Error { get; set; }
    }

    public class InteractionWarningDto
    {
        public string Severity { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public List<string> MedicationsInvolved { get; set; } = new();
        public string Description { get; set; } = string.Empty;
        public string Recommendation { get; set; } = string.Empty;
    }
}
