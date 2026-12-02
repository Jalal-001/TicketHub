using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TicketHub.Application.Exceptions;

namespace TicketHub.Api.ExceptionHandlers
{
    internal sealed class ConflictExceptionHandler(IProblemDetailsService problemDetailsService,
                                          ILogger<ConflictExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if (exception is ConflictException conflictException)
            {
                logger.LogWarning("Conflict: {Message}", conflictException.Message);
                httpContext.Response.StatusCode = StatusCodes.Status409Conflict;

                return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
                {
                    HttpContext = httpContext,
                    Exception = conflictException,
                    ProblemDetails = new ProblemDetails
                    {
                        Type = conflictException.GetType().Name,
                        Title = "Conflict",
                        Detail = conflictException.Message
                    }
                });
            }
            return false;
        }
    }
}
