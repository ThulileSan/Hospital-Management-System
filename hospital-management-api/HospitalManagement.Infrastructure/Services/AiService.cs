using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using HospitalManagement.Application.Interfaces;

namespace HospitalManagement.Infrastructure.Services
{
    public class AiService : IAiService
    {
        private readonly bool _enabled;
        private readonly string _apiKey;
        private readonly string _model;
        private readonly string _apiUrl;
        private readonly HttpClient _httpClient;
        private readonly ILogger<AiService> _logger;

        public AiService(IConfiguration configuration, HttpClient httpClient, ILogger<AiService> logger)
        {
            _enabled = bool.TryParse(configuration["Ai:Enabled"], out var en) && en;
            _apiKey = configuration["Ai:ApiKey"] ?? string.Empty;
            _model = configuration["Ai:Model"] ?? "llama-3.3-70b-versatile";
            _apiUrl = configuration["Ai:ApiUrl"] ?? "https://api.groq.com/openai/v1/chat/completions";
            _httpClient = httpClient;
            _logger = logger;
        }

        public bool IsEnabled => _enabled && !string.IsNullOrWhiteSpace(_apiKey);

        public async Task<string> GeneratePatientSummaryAsync(
            string patientName,
            int age,
            string gender,
            string? bloodType,
            string? allergies,
            IEnumerable<MedicalRecordSummary> medicalRecords,
            CancellationToken cancellationToken = default)
        {
            if (!IsEnabled)
            {
                _logger.LogInformation("AI disabled; skipping summary generation.");
                return "AI summary is not enabled.";
            }

            var recordsList = medicalRecords.ToList();
            if (recordsList.Count == 0)
            {
                return "No medical records on file for this patient.";
            }

            var prompt = BuildPrompt(patientName, age, gender, bloodType, allergies, recordsList);

            try
            {
                var requestBody = new
                {
                    model = _model,
                    messages = new[]
                    {
                        new { role = "system", content = "You are a medical assistant AI integrated into a hospital management system. Your job is to summarize patient medical histories for doctors.\n\nYour summary MUST include:\n1. Key diagnoses and recurring conditions\n2. Any known allergies (critical for treatment decisions)\n3. Current and past treatments\n4. Active prescriptions and medications\n5. Notable patterns (e.g. frequent visits for same condition, worsening symptoms)\n6. Any gaps or concerns (e.g. no recent follow-up for a chronic condition)\n\nBe professional and concise. Use a short paragraph followed by bullet points for key items. Do not make up information not provided in the data. If data is missing or incomplete, note it." },
                        new { role = "user", content = prompt }
                    },
                    temperature = 0.3,
                    max_tokens = 800
                };

                var json = JsonSerializer.Serialize(requestBody);
                var request = new HttpRequestMessage(HttpMethod.Post, _apiUrl)
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                };
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);

                var response = await _httpClient.SendAsync(request, cancellationToken);
                response.EnsureSuccessStatusCode();

                var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
                using var doc = JsonDocument.Parse(responseJson);
                var summary = doc.RootElement
                    .GetProperty("choices")[0]
                    .GetProperty("message")
                    .GetProperty("content")
                    .GetString();

                _logger.LogInformation("AI summary generated for patient {Name}.", patientName);
                return summary ?? "Unable to generate summary.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate AI summary for patient {Name}.", patientName);
                return "Failed to generate AI summary. Please try again later.";
            }
        }

        private static string BuildPrompt(
            string patientName,
            int age,
            string gender,
            string? bloodType,
            string? allergies,
            List<MedicalRecordSummary> records)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Patient: {patientName}");
            sb.AppendLine($"Age: {age}, Gender: {gender}");
            if (!string.IsNullOrWhiteSpace(bloodType))
                sb.AppendLine($"Blood Type: {bloodType}");
            if (!string.IsNullOrWhiteSpace(allergies))
                sb.AppendLine($"Allergies: {allergies}");
            sb.AppendLine();
            sb.AppendLine($"Medical Records ({records.Count} total):");
            sb.AppendLine();

            foreach (var record in records)
            {
                sb.AppendLine($"- Visit Date: {record.VisitDate:yyyy-MM-dd}");
                sb.AppendLine($"  Doctor: {record.DoctorName}");
                if (!string.IsNullOrWhiteSpace(record.Diagnosis))
                    sb.AppendLine($"  Diagnosis: {record.Diagnosis}");
                if (!string.IsNullOrWhiteSpace(record.Treatment))
                    sb.AppendLine($"  Treatment: {record.Treatment}");
                if (!string.IsNullOrWhiteSpace(record.Notes))
                    sb.AppendLine($"  Notes: {record.Notes}");

                var prescriptions = record.Prescriptions.ToList();
                if (prescriptions.Count > 0)
                {
                    sb.AppendLine("  Prescriptions:");
                    foreach (var p in prescriptions)
                    {
                        var status = p.IsActive ? "Active" : "Inactive";
                        sb.AppendLine($"    - {p.MedicationName} {p.Dosage}, {p.Frequency}, {p.DurationDays} days ({status})");
                    }
                }
                sb.AppendLine();
            }

            sb.AppendLine("Please provide a comprehensive summary of this patient's medical history.");
            sb.AppendLine("Start with a brief overview paragraph, then list key findings as bullet points:");
            sb.AppendLine("- Diagnoses and conditions (most recent first)");
            sb.AppendLine("- Allergies (if any)");
            sb.AppendLine("- Active medications");
            sb.AppendLine("- Treatment patterns or concerns");
            sb.AppendLine("If there are no records for a category, state 'No data available.'");
            return sb.ToString();
        }
    }
}
