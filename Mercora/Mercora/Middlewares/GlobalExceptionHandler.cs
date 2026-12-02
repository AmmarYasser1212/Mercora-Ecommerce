using FluentValidation;
using Mercora.Application.Exceptions;
using Mercora.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Mercora.Middlewares
{
    public class GlobalExceptionHandler(
   
     ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            int statusCode;
            string title;

            if (exception is AppException appEx)
            {
                statusCode = appEx.StatusCode;
                title = appEx.Message;
                logger.LogWarning("{ExceptionType}: {Message}", exception.GetType().Name, exception.Message);
            }
            else
            {
                statusCode = StatusCodes.Status500InternalServerError;
                title = "An unexpected error occurred.";
                logger.LogError(exception, "Unhandled exception at {Path}", httpContext.Request.Path);

            }

            var problem = new ProblemDetails { Status = statusCode, Title = title };

            httpContext.Response.StatusCode = statusCode;
            httpContext.Response.ContentType = "application/problem+json";
            await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);

            return true; // tells the framework: "handled, don't let it propagate further"


        }
    }
}
