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

        public async Task<DrugInteractionResult> CheckDrugInteractionsAsync(
            int age,
            string gender,
            string? allergies,
            IEnumerable<string> existingMedications,
            IEnumerable<string> proposedMedications,
            string? activeConditions,
            CancellationToken cancellationToken = default)
        {
            var proposedList = proposedMedications
                .Where(m => !string.IsNullOrWhiteSpace(m))
                .Select(m => m.Trim())
                .ToList();

            if (proposedList.Count == 0)
            {
                return new DrugInteractionResult(
                    "None", "No medications provided to check.",
                    Array.Empty<InteractionWarning>(), true);
            }

            if (!IsEnabled)
            {
                _logger.LogInformation("AI disabled; skipping drug interaction check.");
                return new DrugInteractionResult(
                    "Unknown", "AI drug interaction checking is not enabled.",
                    Array.Empty<InteractionWarning>(), false,
                    "AI service is not configured.");
            }

            var existingList = existingMedications
                .Where(m => !string.IsNullOrWhiteSpace(m))
                .Select(m => m.Trim())
                .ToList();

            var prompt = BuildInteractionPrompt(age, gender, allergies, existingList, proposedList, activeConditions);

            try
            {
                var requestBody = new
                {
                    model = _model,
                    messages = new[]
                    {
                        new { role = "system", content = InteractionSystemPrompt },
                        new { role = "user", content = prompt }
                    },
                    temperature = 0.2,
                    max_tokens = 1200,
                    response_format = new { type = "json_object" }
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
                var content = doc.RootElement
                    .GetProperty("choices")[0]
                    .GetProperty("message")
                    .GetProperty("content")
                    .GetString();

                if (string.IsNullOrWhiteSpace(content))
                {
                    return new DrugInteractionResult(
                        "Unknown", "The AI returned an empty response.",
                        Array.Empty<InteractionWarning>(), false, "Empty AI response.");
                }

                var result = ParseInteractionResponse(content);
                _logger.LogInformation("Drug interaction check completed. Overall risk: {Risk}.", result.OverallRisk);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to check drug interactions.");
                return new DrugInteractionResult(
                    "Unknown", "Failed to check drug interactions. Please try again later.",
                    Array.Empty<InteractionWarning>(), false, ex.Message);
            }
        }

        private const string InteractionSystemPrompt =
            "You are a clinical pharmacology AI assistant integrated into a hospital management system. " +
            "Your job is to analyze proposed medications against a patient's existing medications, allergies, and conditions to identify safety issues.\n\n" +
            "Check for these interaction types:\n" +
            "- Drug-Drug: dangerous interactions between medications\n" +
            "- Drug-Allergy: proposed drug conflicts with a documented allergy\n" +
            "- Drug-Condition: drug is contraindicated for a patient condition\n" +
            "- Duplicate Therapy: proposed drug duplicates an existing medication or class\n" +
            "- Dosage: age-related or general dosage concerns\n\n" +
            "Respond ONLY with a valid JSON object in exactly this shape:\n" +
            "{\n" +
            "  \"overallRisk\": \"None|Low|Moderate|High|Critical\",\n" +
            "  \"summary\": \"one or two sentence plain-language overview\",\n" +
            "  \"warnings\": [\n" +
            "    {\n" +
            "      \"severity\": \"Low|Moderate|High|Critical\",\n" +
            "      \"type\": \"Drug-Drug|Drug-Allergy|Drug-Condition|Duplicate Therapy|Dosage\",\n" +
            "      \"medicationsInvolved\": [\"drug names\"],\n" +
            "      \"description\": \"what the interaction is and why it matters\",\n" +
            "      \"recommendation\": \"clear clinical recommendation\"\n" +
            "    }\n" +
            "  ]\n" +
            "}\n\n" +
            "If no interactions are found, return overallRisk 'None' and an empty warnings array. " +
            "Base overallRisk on the highest-severity warning. Only report clinically significant issues. " +
            "Do not invent medications or conditions not provided. This is decision support only, not a substitute for professional judgment.";

        private static string BuildInteractionPrompt(
            int age,
            string gender,
            string? allergies,
            List<string> existingMedications,
            List<string> proposedMedications,
            string? activeConditions)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Patient profile:");
            sb.AppendLine($"- Age: {age}");
            sb.AppendLine($"- Gender: {gender}");
            sb.AppendLine($"- Known allergies: {(string.IsNullOrWhiteSpace(allergies) ? "None documented" : allergies)}");
            sb.AppendLine($"- Active conditions/diagnoses: {(string.IsNullOrWhiteSpace(activeConditions) ? "None documented" : activeConditions)}");
            sb.AppendLine();

            sb.AppendLine("Current active medications:");
            if (existingMedications.Count == 0)
                sb.AppendLine("- None");
            else
                foreach (var m in existingMedications)
                    sb.AppendLine($"- {m}");
            sb.AppendLine();

            sb.AppendLine("Proposed new medication(s) to prescribe:");
            foreach (var m in proposedMedications)
                sb.AppendLine($"- {m}");
            sb.AppendLine();

            sb.AppendLine("Analyze the proposed medication(s) for interactions with the existing medications, allergies, and conditions. Return the JSON object as specified.");
            return sb.ToString();
        }

        private static DrugInteractionResult ParseInteractionResponse(string content)
        {
            using var doc = JsonDocument.Parse(content);
            var root = doc.RootElement;

            var overallRisk = root.TryGetProperty("overallRisk", out var riskEl)
                ? riskEl.GetString() ?? "Unknown"
                : "Unknown";

            var summary = root.TryGetProperty("summary", out var sumEl)
                ? sumEl.GetString() ?? string.Empty
                : string.Empty;

            var warnings = new List<InteractionWarning>();
            if (root.TryGetProperty("warnings", out var warnsEl) && warnsEl.ValueKind == JsonValueKind.Array)
            {
                foreach (var w in warnsEl.EnumerateArray())
                {
                    var severity = w.TryGetProperty("severity", out var sev) ? sev.GetString() ?? "Low" : "Low";
                    var type = w.TryGetProperty("type", out var t) ? t.GetString() ?? "Drug-Drug" : "Drug-Drug";
                    var description = w.TryGetProperty("description", out var d) ? d.GetString() ?? string.Empty : string.Empty;
                    var recommendation = w.TryGetProperty("recommendation", out var r) ? r.GetString() ?? string.Empty : string.Empty;

                    var meds = new List<string>();
                    if (w.TryGetProperty("medicationsInvolved", out var medsEl) && medsEl.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var m in medsEl.EnumerateArray())
                        {
                            var val = m.GetString();
                            if (!string.IsNullOrWhiteSpace(val))
                                meds.Add(val);
                        }
                    }

                    warnings.Add(new InteractionWarning(severity, type, meds, description, recommendation));
                }
            }

            return new DrugInteractionResult(overallRisk, summary, warnings, true);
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
