using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace StudentReview.Middlewares
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            var traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;

            _logger.LogError(exception, "Unhandled exception captured. TraceId: {TraceId}, Message: {Message}", traceId, exception.Message);

            var isAjaxOrApi = httpContext.Request.Headers.Accept.ToString().Contains("application/json", StringComparison.OrdinalIgnoreCase) ||
                              httpContext.Request.Path.StartsWithSegments("/api", StringComparison.OrdinalIgnoreCase) ||
                              httpContext.Request.Headers.XRequestedWith == "XMLHttpRequest";

            var statusCode = exception switch
            {
                KeyNotFoundException => StatusCodes.Status404NotFound,
                UnauthorizedAccessException => StatusCodes.Status401Unauthorized,
                ArgumentException or ArgumentNullException => StatusCodes.Status400BadRequest,
                DbUpdateConcurrencyException => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status500InternalServerError
            };

            if (isAjaxOrApi)
            {
                var problemDetails = new ProblemDetails
                {
                    Status = statusCode,
                    Title = GetTitle(statusCode),
                    Type = $"https://httpstatuses.com/{statusCode}",
                    Detail = statusCode == StatusCodes.Status409Conflict
                        ? "The record you attempted to edit was modified by another user after you got the original value. Please refresh and try again."
                        : "An unexpected error occurred. Please refer to the trace ID for more details.",
                    Instance = httpContext.Request.Path
                };

                problemDetails.Extensions["traceId"] = traceId;

                httpContext.Response.StatusCode = statusCode;
                await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

                return true;
            }

            if (exception is DbUpdateConcurrencyException)
            {
                var factory = httpContext.RequestServices.GetRequiredService<ITempDataDictionaryFactory>();
                var tempData = factory.GetTempData(httpContext);

                tempData["Error"] = "The record you attempted to edit was modified by another user recently. Please review the updated details and try again.";
                tempData.Save();

                var referer = httpContext.Request.Headers.Referer.ToString();
                if (!string.IsNullOrEmpty(referer))
                {
                    httpContext.Response.Redirect(referer);
                    return true;
                }
            }

            return false;
        }

        private static string GetTitle(int statusCode) => statusCode switch
        {
            StatusCodes.Status400BadRequest => "Bad Request",
            StatusCodes.Status401Unauthorized => "Unauthorized",
            StatusCodes.Status403Forbidden => "Forbidden",
            StatusCodes.Status404NotFound => "Not Found",
            StatusCodes.Status409Conflict => "Concurrency Conflict",
            _ => "Internal Server Error"
        };
    }
}