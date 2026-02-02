using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using SalesManager.Application.Interfaces;
using SalesManager.Infrastructure.ExternalServices;
using System.Text;

namespace SalesManager.Api.Configuration;

public static class JwtConfiguration
{
    public static IServiceCollection AddJwtConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        var key = Encoding.ASCII.GetBytes(configuration["JwtSettings:Key"] ?? "your-super-secret-key-here-that-is-at-least-32-characters-long");

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.RequireHttpsMetadata = false;
            options.SaveToken = true;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = configuration["JwtSettings:Issuer"] ?? "SalesManagerApi",
                ValidateAudience = true,
                ValidAudience = configuration["JwtSettings:Audience"] ?? "SalesManagerClient",
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };

            // Customiza as respostas de erro de autenticação
            options.Events = new JwtBearerEvents
            {
                OnChallenge = context =>
                {
                    // Evita a resposta padrão
                    context.HandleResponse();

                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    context.Response.ContentType = "application/json";

                    var result = System.Text.Json.JsonSerializer.Serialize(new 
                    { 
                        mensagem = "Token de autenticação inválido ou expirado" 
                    });

                    return context.Response.WriteAsync(result);
                },
                OnForbidden = context =>
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    context.Response.ContentType = "application/json";

                    var result = System.Text.Json.JsonSerializer.Serialize(new 
                    { 
                        mensagem = "Você não tem permissão para acessar este recurso" 
                    });

                    return context.Response.WriteAsync(result);
                }
            };
        });

        services.AddAuthorization();
        // JwtService registrado em Infrastructure.DependencyInjection

        return services;
    }
}
