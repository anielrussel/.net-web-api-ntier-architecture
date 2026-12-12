using Microsoft.AspNetCore.Diagnostics;
using NTierArchitecture.Application.Common.Exceptions;
using NTierArchitecture.Application.Common.Models;

namespace NTierArchitecture.WebAPI.Exceptions
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var (statusCode, message, errors) = exception switch
            {
                NotFoundException ex => (StatusCodes.Status404NotFound, ex.Message, (object?)null),

                UnauthorizedException ex => (StatusCodes.Status401Unauthorized, ex.Message, (object?)null),

                ForbiddenException ex => (StatusCodes.Status403Forbidden, ex.Message, (object?)null),

                ConflictException ex => (StatusCodes.Status409Conflict, ex.Message, (object?)null),

                ValidationException ex => (StatusCodes.Status400BadRequest, ex.Message, ex.Errors),

                _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.", (object?)null)
            };

            if (statusCode == StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(exception, "An unexpected error occurred while processing the request.");
            }

            httpContext.Response.StatusCode = statusCode;
            httpContext.Response.ContentType = "application/json";

            var response = ApiResponse<object>.ErrorResponse(message, errors, statusCode);

            await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

            return true;
        }
    }
}
