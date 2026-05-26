using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StudentReview.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace StudentReview.Services
{
    public class LLMStudioAIService : IAIService
    {
        private readonly HttpClient _httpClient;
        private readonly LLMStudioSettings _settings;
        private readonly ILogger<LLMStudioAIService> _logger;

        public LLMStudioAIService(HttpClient httpClient, IOptions<LLMStudioSettings> options, ILogger<LLMStudioAIService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
            _settings = options.Value;
        }

        public async Task<(string OverallRemarks, Dictionary<Guid, string> SubjectRemarks)> GenerateReportCardRemarksAsync(
            string studentName,
            decimal totalObtained,
            decimal totalFull,
            decimal percentage,
            bool isPassed,
            IEnumerable<(Guid SubjectId, string SubjectCode, string SubjectName, decimal Marks, decimal FullMarks, decimal PassMarks)> subjects,
            CancellationToken cancellationToken = default)
        {
            var subjectsList = subjects.ToList();
            var subjectsSummary = string.Join("\n", subjectsList.Select(s =>
                $"- {s.SubjectCode} ({s.SubjectName}): Scored {s.Marks}/{s.FullMarks} (Pass: {s.PassMarks}, Status: {(s.Marks >= s.PassMarks ? "Passed" : "Failed")})"));

            string status = isPassed ? "Passed" : "Failed";

            string prompt = $@"
Generate professional academic report card remarks for a student in valid JSON format matching the requested schema.
Student Name: {studentName}
Overall Performance: {totalObtained}/{totalFull} ({percentage:F2}%)
Final Term Status: {status}

Subject performance:
{subjectsSummary}";

            var responseFormat = new ResponseFormat
            {
                Type = "json_schema",
                JsonSchema = new JsonSchemaDetail
                {
                    Name = "report_card_remarks_schema",
                    Strict = true,
                    Schema = new Dictionary<string, object>
                    {
                        ["type"] = "object",
                        ["properties"] = new Dictionary<string, object>
                        {
                            ["overall_remarks"] = new Dictionary<string, object>
                            {
                                ["type"] = "string",
                                ["description"] = "A brief 2-sentence encouraging principal summary under 50 words focusing on strengths and improvements."
                            },
                            ["subject_remarks"] = new Dictionary<string, object>
                            {
                                ["type"] = "object",
                                ["description"] = "Subject-specific remarks where keys are the subject codes (e.g. MATH-101) and values are 1-sentence remarks under 15 words.",
                                ["additionalProperties"] = new Dictionary<string, object>
                                {
                                    ["type"] = "string"
                                }
                            }
                        },
                        ["required"] = new[] { "overall_remarks", "subject_remarks" },
                        ["additionalProperties"] = false
                    }
                }
            };

            try
            {
                var responseText = await CallLMStudioApiAsync(
                    prompt,
                    "You are an objective academic teacher who only replies in raw JSON matching the requested schema.",
                    responseFormat,
                    cancellationToken
                );

                var jsonText = CleanJsonString(responseText);

                using var doc = JsonDocument.Parse(jsonText);
                var root = doc.RootElement;

                string overallRemarks;
                if (root.TryGetProperty("overall_remarks", out var overallRemarksElem))
                {
                    overallRemarks = overallRemarksElem.GetString() ?? "Completed the term requirements.";
                }
                else
                {
                    _logger.LogWarning("Missing 'overall_remarks' key in LLM JSON response. Falling back to default.");
                    overallRemarks = isPassed
                        ? $"Overall, {studentName} has passed the term with a satisfactory academic performance."
                        : $"{studentName} did not meet the passing criteria for all subjects and requires extra academic support.";
                }

                var subjectRemarks = new Dictionary<Guid, string>();

                if (root.TryGetProperty("subject_remarks", out var subjectRemarksElem))
                {
                    foreach (var subject in subjectsList)
                    {
                        string remark = "";
                        if (subjectRemarksElem.TryGetProperty(subject.SubjectCode, out var valCode))
                        {
                            remark = valCode.GetString() ?? "";
                        }
                        else if (subjectRemarksElem.TryGetProperty(subject.SubjectName, out var valName))
                        {
                            remark = valName.GetString() ?? "";
                        }

                        if (string.IsNullOrWhiteSpace(remark))
                        {
                            remark = subject.Marks >= subject.PassMarks
                                ? $"Demonstrated solid performance in {subject.SubjectName}."
                                : $"Needs additional guidance and effort in {subject.SubjectName}.";
                        }

                        subjectRemarks[subject.SubjectId] = remark;
                    }
                }
                else
                {
                    _logger.LogWarning("Missing 'subject_remarks' key in LLM JSON response. Falling back to default subject remarks.");
                    foreach (var s in subjectsList)
                    {
                        subjectRemarks[s.SubjectId] = s.Marks >= s.PassMarks
                            ? $"Solid understanding of core concepts in {s.SubjectName}."
                            : $"Requires focused review to master the curriculum of {s.SubjectName}.";
                    }
                }

                return (overallRemarks, subjectRemarks);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to call AI or parse response. Gracefully falling back to rule-based static remarks.");

                var overallRemarks = isPassed
                    ? $"Overall, {studentName} has passed the term with a satisfactory academic performance."
                    : $"{studentName} did not meet the passing criteria for all subjects and requires extra academic support.";

                var subjectRemarks = subjectsList.ToDictionary(
                    s => s.SubjectId,
                    s => s.Marks >= s.PassMarks
                        ? $"Solid understanding of core concepts in {s.SubjectName}."
                        : $"Requires focused review to master the curriculum of {s.SubjectName}."
                );

                return (overallRemarks, subjectRemarks);
            }
        }

        private async Task<string> CallLMStudioApiAsync(
            string prompt,
            string systemMessage,
            ResponseFormat responseFormat,
            CancellationToken cancellationToken)
        {
            var requestUrl = $"{_settings.BaseUrl.TrimEnd('/')}/chat/completions";
            var payload = new ChatCompletionRequest
            {
                Model = _settings.ModelName,
                Messages = new List<ChatMessage>
                {
                    new() { Role = "system", Content = systemMessage },
                    new() { Role = "user", Content = prompt }
                },
                Temperature = 0.5f,
                MaxTokens = 2048,
                ResponseFormat = responseFormat
            };

            using var request = new HttpRequestMessage(HttpMethod.Post, requestUrl);
            if (!string.IsNullOrEmpty(_settings.ApiKey))
            {
                request.Headers.Add("Authorization", $"Bearer {_settings.ApiKey}");
            }

            var jsonPayload = JsonSerializer.Serialize(payload);
            request.Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            var response = await _httpClient.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("LM Studio endpoint returned status {StatusCode}", response.StatusCode);
                throw new HttpRequestException($"Server returned unsuccessful code: {response.StatusCode}");
            }

            var responseString = await response.Content.ReadAsStringAsync(cancellationToken);
            var result = JsonSerializer.Deserialize<ChatCompletionResponse>(responseString);
            return result?.Choices?.FirstOrDefault()?.Message?.Content?.Trim() ?? string.Empty;
        }


        private string CleanJsonString(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return "{}";

            var match = Regex.Match(input, @"\{.*\}", RegexOptions.Singleline);
            if (match.Success)
            {
                return match.Value.Trim();
            }

            return input.Trim();
        }

        private class ChatCompletionRequest
        {
            [JsonPropertyName("model")] public string Model { get; set; } = string.Empty;
            [JsonPropertyName("messages")] public List<ChatMessage> Messages { get; set; } = new();
            [JsonPropertyName("temperature")] public float Temperature { get; set; }
            [JsonPropertyName("max_tokens")] public int MaxTokens { get; set; }
            [JsonPropertyName("response_format")] public ResponseFormat? ResponseFormat { get; set; }
        }

        private class ResponseFormat
        {
            [JsonPropertyName("type")] public string Type { get; set; } = "json_schema";
            [JsonPropertyName("json_schema")] public JsonSchemaDetail? JsonSchema { get; set; }
        }

        private class JsonSchemaDetail
        {
            [JsonPropertyName("name")] public string Name { get; set; } = string.Empty;
            [JsonPropertyName("strict")] public bool Strict { get; set; } = true;
            [JsonPropertyName("schema")] public object Schema { get; set; } = new();
        }

        private class ChatMessage
        {
            [JsonPropertyName("role")] public string Role { get; set; } = string.Empty;
            [JsonPropertyName("content")] public string Content { get; set; } = string.Empty;
        }

        private class ChatCompletionResponse
        {
            [JsonPropertyName("choices")] public List<Choice>? Choices { get; set; }
        }

        private class Choice
        {
            [JsonPropertyName("message")] public ChatMessage? Message { get; set; }
        }
    }
}