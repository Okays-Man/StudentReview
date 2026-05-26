using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Moq.Protected;
using FluentAssertions;
using StudentReview.Services;
using StudentReview.Settings;
using Xunit;

namespace StudentReview.Tests.Services
{
    public class LLMStudioAIServiceTests
    {
        private readonly Mock<HttpMessageHandler> _httpHandlerMock = new();
        private readonly Mock<ILogger<LLMStudioAIService>> _loggerMock = new();
        private readonly IOptions<LLMStudioSettings> _settingsOptions;

        public LLMStudioAIServiceTests()
        {
            var settings = new LLMStudioSettings
            {
                BaseUrl = "http://localhost:1234/v1",
                ModelName = "test-model",
                ApiKey = "mock-key"
            };
            _settingsOptions = Options.Create(settings);
        }

        [Fact]
        public async Task GenerateReportCardRemarksAsync_WithValidJsonResponse_ParsesCorrectly()
        {
            var subjectId = Guid.NewGuid();
            var subjects = new List<(Guid SubjectId, string SubjectCode, string SubjectName, decimal Marks, decimal FullMarks, decimal PassMarks)>
            {
                (subjectId, "MATH-101", "Mathematics", 85m, 100m, 40m)
            };

            string responseJson = @"{
                ""choices"": [
                    {
                        ""message"": {
                            ""role"": ""assistant"",
                            ""content"": ""{\""overall_remarks\"": \""David performed excellently this term.\"", \""subject_remarks\"": {\""MATH-101\"": \""Showed strong skills in math.\""}}""
                        }
                    }
                ]
            }";

            SetupMockHttpClient(HttpStatusCode.OK, responseJson);

            var httpClient = new HttpClient(_httpHandlerMock.Object);
            var service = new LLMStudioAIService(httpClient, _settingsOptions, _loggerMock.Object);

            var result = await service.GenerateReportCardRemarksAsync(
                "David M.", 85m, 100m, 85m, true, subjects, CancellationToken.None);

            result.OverallRemarks.Should().Be("David performed excellently this term.");
            result.SubjectRemarks.Should().ContainKey(subjectId);
            result.SubjectRemarks[subjectId].Should().Be("Showed strong skills in math.");
        }

        [Fact]
        public async Task GenerateReportCardRemarksAsync_WithMarkdownWrappedJson_CleansAndParsesCorrectly()
        {
            var subjectId = Guid.NewGuid();
            var subjects = new List<(Guid SubjectId, string SubjectCode, string SubjectName, decimal Marks, decimal FullMarks, decimal PassMarks)>
            {
                (subjectId, "SCI-103", "Science", 90m, 100m, 40m)
            };

            string responseJson = @"{
                ""choices"": [
                    {
                        ""message"": {
                            ""role"": ""assistant"",
                            ""content"": ""```json\n{\""overall_remarks\"": \""A solid term.\"", \""subject_remarks\"": {\""SCI-103\"": \""Exceptional laboratory participation.\""}}\n```""
                        }
                    }
                ]
            }";

            SetupMockHttpClient(HttpStatusCode.OK, responseJson);

            var httpClient = new HttpClient(_httpHandlerMock.Object);
            var service = new LLMStudioAIService(httpClient, _settingsOptions, _loggerMock.Object);

            var result = await service.GenerateReportCardRemarksAsync(
                "Aarav S.", 90m, 100m, 90m, true, subjects, CancellationToken.None);

            result.OverallRemarks.Should().Be("A solid term.");
            result.SubjectRemarks[subjectId].Should().Be("Exceptional laboratory participation.");
        }

        [Fact]
        public async Task GenerateReportCardRemarksAsync_WhenApiFails_GracefullyFallsBackToRuleBasedRemarks()
        {
            var subjectId = Guid.NewGuid();
            var subjects = new List<(Guid SubjectId, string SubjectCode, string SubjectName, decimal Marks, decimal FullMarks, decimal PassMarks)>
            {
                (subjectId, "MATH-101", "Mathematics", 35m, 100m, 40m) 
            };

            SetupMockHttpClient(HttpStatusCode.InternalServerError, "Error occurred");

            var httpClient = new HttpClient(_httpHandlerMock.Object);
            var service = new LLMStudioAIService(httpClient, _settingsOptions, _loggerMock.Object);

            var result = await service.GenerateReportCardRemarksAsync(
                "David M.", 35m, 100m, 35m, false, subjects, CancellationToken.None);

            result.OverallRemarks.Should().Contain("David M.");
            result.OverallRemarks.Should().Contain("requires extra academic support");
            result.SubjectRemarks[subjectId].Should().Contain("Requires focused review");
            _loggerMock.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Failed to call AI or parse response")),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Once);
        }

        private void SetupMockHttpClient(HttpStatusCode statusCode, string content)
        {
            _httpHandlerMock.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = statusCode,
                    Content = new StringContent(content, Encoding.UTF8, "application/json")
                });
        }
    }
}