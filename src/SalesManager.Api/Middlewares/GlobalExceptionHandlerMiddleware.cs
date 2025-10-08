using FluentValidation;
using System.Net;
using System.Text.Json;

namespace SalesManager.Api.Middlewares;

/// <summary>
/// Middleware global para tratamento de exceções
/// </summary>
public class GlobalExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

    public GlobalExceptionHandlerMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlerMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var response = exception switch
        {
            ValidationException validationException => HandleValidationException(context, validationException),
            UnauthorizedAccessException unauthorizedException => HandleUnauthorizedException(context, unauthorizedException),
            KeyNotFoundException notFoundException => HandleNotFoundException(context, notFoundException),
            InvalidOperationException invalidOpException => HandleInvalidOperationException(context, invalidOpException),
            _ => HandleGenericException(context, exception)
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }

    private object HandleValidationException(HttpContext context, ValidationException validationException)
    {
        context.Response.StatusCode = (int)HttpStatusCode.UnprocessableEntity;

        _logger.LogWarning("Erro de validação na rota {Path}: {Errors}", 
            context.Request.Path, 
            string.Join(", ", validationException.Errors.Select(e => e.ErrorMessage)));

        // Retorna apenas as mensagens de erro, sem detalhes técnicos
        var errors = validationException.Errors
            .GroupBy(x => x.PropertyName)
            .ToDictionary(
                g => char.ToLowerInvariant(g.Key[0]) + g.Key.Substring(1), // camelCase
                g => g.Select(x => x.ErrorMessage).ToArray()
            );

        return new { errors };
    }

    private object HandleUnauthorizedException(HttpContext context, UnauthorizedAccessException exception)
    {
        context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;

        _logger.LogWarning("Acesso não autorizado na rota {Path}: {Message}", 
            context.Request.Path, 
            exception.Message);

        return new { mensagem = exception.Message };
    }

    private object HandleNotFoundException(HttpContext context, KeyNotFoundException exception)
    {
        context.Response.StatusCode = (int)HttpStatusCode.NotFound;

        _logger.LogWarning("Recurso não encontrado na rota {Path}: {Message}", 
            context.Request.Path, 
            exception.Message);

        return new { mensagem = exception.Message };
    }

    private object HandleInvalidOperationException(HttpContext context, InvalidOperationException exception)
    {
        context.Response.StatusCode = (int)HttpStatusCode.Conflict;

        _logger.LogWarning("Operação inválida na rota {Path}: {Message}", 
            context.Request.Path, 
            exception.Message);

        return new { mensagem = exception.Message };
    }

    private object HandleGenericException(HttpContext context, Exception exception)
    {
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

        _logger.LogError(exception, "Erro interno no servidor na rota {Path}", context.Request.Path);

        // Em produção, não expor detalhes do erro
        var isDevelopment = context.RequestServices
            .GetRequiredService<IWebHostEnvironment>()
            .IsDevelopment();

        return new 
        { 
            mensagem = isDevelopment 
                ? exception.Message 
                : "Ocorreu um erro interno no servidor. Tente novamente mais tarde."
        };
    }
}

/// <summary>
/// Extension method para registrar o middleware
/// </summary>
public static class GlobalExceptionHandlerMiddlewareExtensions
{
    public static IApplicationBuilder UseGlobalExceptionHandler(this IApplicationBuilder app)
    {
        return app.UseMiddleware<GlobalExceptionHandlerMiddleware>();
    }
}

