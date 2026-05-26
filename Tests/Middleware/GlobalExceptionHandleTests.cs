using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using FluentAssertions;
using StudentReview.Middlewares;
using Xunit;

namespace StudentReview.Tests.Middleware
{
    public class GlobalExceptionHandlerTests
    {
        private readonly Mock<ILogger<GlobalExceptionHandler>> _loggerMock = new();
        private readonly GlobalExceptionHandler _handler;

        public GlobalExceptionHandlerTests()
        {
            _handler = new GlobalExceptionHandler(_loggerMock.Object);
        }

        [Fact]
        public async Task TryHandleAsync_OnAjaxRequest_ReturnsJSONProblemDetailsWithCorrectStatus()
        {
            var context = new DefaultHttpContext();
            context.Request.Headers.Accept = "application/json";
            context.Request.Path = "/api/classes";

            var stream = new MemoryStream();
            context.Response.Body = stream;

            var exception = new KeyNotFoundException("Class ID not found.");

            var result = await _handler.TryHandleAsync(context, exception, CancellationToken.None);

            result.Should().BeTrue();
            context.Response.StatusCode.Should().Be(StatusCodes.Status404NotFound);
            context.Response.ContentType.Should().Contain("application/json");

            stream.Seek(0, SeekOrigin.Begin);
            using var reader = new StreamReader(stream);
            var rawJson = await reader.ReadToEndAsync();

            var problemDetails = JsonSerializer.Deserialize<ProblemDetails>(rawJson);
            problemDetails.Should().NotBeNull();
            problemDetails!.Status.Should().Be(404);
            problemDetails.Title.Should().Be("Not Found");
        }

        [Fact]
        public async Task TryHandleAsync_OnConcurrencyException_DuringAjax_Returns409Conflict()
        {
            var context = new DefaultHttpContext();
            context.Request.Headers.Accept = "application/json";
            context.Response.Body = new MemoryStream();

            var exception = new DbUpdateConcurrencyException("Optimistic concurrency token failed.");

            var result = await _handler.TryHandleAsync(context, exception, CancellationToken.None);

            result.Should().BeTrue();
            context.Response.StatusCode.Should().Be(StatusCodes.Status409Conflict);
        }
    }
}