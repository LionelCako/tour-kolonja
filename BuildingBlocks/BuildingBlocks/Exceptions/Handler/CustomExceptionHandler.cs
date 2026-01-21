using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace BuildingBlocks.Exceptions.Handler
{
    public class CustomExceptionHandler
        (ILogger<CustomExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
        {
            logger.LogError("ERROR ! : {timeOfOccurrence} : Error Message : {exceptionMessage}", DateTime.UtcNow, exception.Message);

            (string ErrorTitle, string ErrorDetail, int StatusCode) details = exception switch
            {
                BadRequestException badRequestException => 
                (
                    badRequestException.GetType().Name, 
                    badRequestException.Message,
                    context.Response.StatusCode = StatusCodes.Status400BadRequest
                ),
                ValidationException =>
                (
                    exception.Message,
                    exception.GetType().Name,
                    context.Response.StatusCode = StatusCodes.Status400BadRequest
                ),
                NotFoundException notFoundException => 
                (
                    notFoundException.GetType().Name,
                    notFoundException.Message,
                    context.Response.StatusCode = StatusCodes.Status404NotFound
                ),
                InternalServerException internalServerException => 
                (
                    internalServerException.GetType().Name, 
                    internalServerException.Message,
                    context.Response.StatusCode = StatusCodes.Status500InternalServerError
                ),
                _ => 
                (
                    exception.Message,
                    exception.GetType().Name,
                    context.Response.StatusCode = StatusCodes.Status500InternalServerError
                )
            };

            var problemDetails = new ProblemDetails()
            {
                Title = details.ErrorTitle,
                Detail = details.ErrorDetail,
                Status = details.StatusCode,
                Instance = context.Request.Path
            };

            problemDetails.Extensions.Add("traceId", context.TraceIdentifier);

            if (exception is ValidationException validationException)
            {
                problemDetails.Extensions.Add("ValidationErrors", validationException.Errors);
            }

            await context.Response.WriteAsJsonAsync(problemDetails, cancellationToken: cancellationToken);
            return true;
        }
    }
}
