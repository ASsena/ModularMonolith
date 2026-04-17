using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace EGeek.Api
{
    public class GlobalException(ILogger<GlobalException> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext context, 
            Exception exception,
            CancellationToken cancellationToken)
        {
            logger.LogError(exception, "An unhandled exception occurred.");
            var problemDetails = new ProblemDetails();

            
            
            if (exception is ArgumentException)
            {
                problemDetails.Title = "Invalid argument";
                problemDetails.Status = StatusCodes.Status400BadRequest;
                problemDetails.Detail = exception.Message;
                context.Response.StatusCode = StatusCodes.Status400BadRequest;

            }
            else
            {
                problemDetails.Title = "An unexpected error occurred";
                problemDetails.Detail = "Please try again later.";
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            }

            context.Response.StatusCode = problemDetails.Status ?? StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            return true;
        }
    }
}
