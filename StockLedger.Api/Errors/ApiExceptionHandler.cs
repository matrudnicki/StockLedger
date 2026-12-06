using System.Net;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using StockLedger.Core;


namespace StockLedger.Api.Errors;

/// <summary>Zamienia wyjątki na odpowiedzi HTTP w formacie ProblemDetails</summary>
public class ApiExceptionHandler : IExceptionHandler
{
    private readonly ILogger<ApiExceptionHandler> _logger;
    private readonly IProblemDetailsService _problemDetailsService;
    
    /// <summary>Tworzy obsługę błędów (parametry wstrzykuje ASP.NET)</summary>
    public ApiExceptionHandler(IProblemDetailsService problemDetailsService, ILogger<ApiExceptionHandler> logger)
    {
        _problemDetailsService = problemDetailsService;
        _logger = logger;
    }

    /// <summary>Wywoływane przez ASP.NET, gdy żądanie skończy się wyjątkiem</summary>
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var problem = CreateProblem(exception);
        if (problem.Status == StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(exception, "Nieoczekiwany błąd");
        }

        httpContext.Response.StatusCode = problem.Status ?? StatusCodes.Status500InternalServerError;
        
        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem
        });
    }

    private ProblemDetails CreateProblem(Exception exception)
    {
        if (exception is EntityNotFoundException)
        {
            return Problem(StatusCodes.Status404NotFound, "Nie znaleziono", exception.Message);
        }

        if (exception is DomainException)
        {
            return Problem(StatusCodes.Status409Conflict, "Naruszona reguła", exception.Message);
        }

        if (exception is ArgumentException)
        {
            return Problem(StatusCodes.Status400BadRequest, "Niepoprawne Dane",  exception.Message);
        }
        return Problem(StatusCodes.Status500InternalServerError, "Błąd serwera", "Wystąpił nieoczekiwany błąd.");
    }

    private static ProblemDetails Problem(int status, string title, string detial)
    {
        return new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detial
        };
    }
}