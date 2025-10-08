using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace SalesManager.Api.Filters;

/// <summary>
/// Filtro para capturar e tratar ValidationException do FluentValidation
/// </summary>
public class ValidationExceptionFilter : IExceptionFilter
{
    private readonly ILogger<ValidationExceptionFilter> _logger;

    public ValidationExceptionFilter(ILogger<ValidationExceptionFilter> logger)
    {
        _logger = logger;
    }

    public void OnException(ExceptionContext context)
    {
        if (context.Exception is ValidationException validationException)
        {
            _logger.LogWarning("Erro de validação na rota {Path}", context.HttpContext.Request.Path);

            // Agrupa os erros por propriedade de forma limpa
            var errors = validationException.Errors
                .GroupBy(x => x.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(x => x.ErrorMessage).ToArray()
                );

            // Cria resposta padronizada e amigável
            var problemDetails = new ValidationProblemDetails(errors)
            {
                Status = StatusCodes.Status422UnprocessableEntity,
                Title = "Erro de Validação",
                Detail = "Um ou mais campos estão inválidos. Verifique os erros abaixo.",
                Instance = context.HttpContext.Request.Path
            };

            context.Result = new UnprocessableEntityObjectResult(problemDetails);
            context.ExceptionHandled = true;
        }
    }
}

