using APBD8.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace APBD8;

public class ExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var statusCode = exception switch
        {
            NotFoundException _ => StatusCodes.Status404NotFound,
            ConflictException _ => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };
        
        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = statusCode,
            Detail = statusCode == 500 ? "Wystąpił błąd serwera" : exception.Message,
            Title = "Wystąpił błąd"
        }, cancellationToken);

        return true;
    }
}