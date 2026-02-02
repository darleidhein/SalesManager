using SalesManager.Api.Configuration;
using SalesManager.Api.Middlewares;
using SalesManager.Application.Behaviors;
using SalesManager.Application;
using SalesManager.Infrastructure;
using FluentValidation;
using MediatR;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

// Application Layer
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(AssemblyReference).Assembly));
builder.Services.AddValidatorsFromAssembly(typeof(AssemblyReference).Assembly);
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
builder.Services.AddAutoMapper(typeof(SalesManager.Infrastructure.Mappings.UserMappingProfile));

// Infrastructure Layer
builder.Services.AddInfrastructure(builder.Configuration);

// API Configuration
builder.Services.AddJwtConfiguration(builder.Configuration);
builder.Services.AddSwaggerConfiguration();
builder.Services.AddCorsConfiguration();

var app = builder.Build();

// Configure the HTTP request pipeline
// Swagger deve estar antes de outros middlewares
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Sales Manager API v1");
    c.RoutePrefix = "swagger"; // Swagger UI available at /swagger
});

// Skip HTTPS redirection in development when using HTTP
// Apenas redireciona para HTTPS em produção
if (app.Environment.IsProduction())
{
    app.UseHttpsRedirection();
}

app.UseCors("AllowReactApp");

// Global Exception Handler - deve vir antes de UseAuthentication
app.UseGlobalExceptionHandler();

// ⚠️ Migrations: Removido de produção - execute manualmente via CLI
// if (app.Environment.IsDevelopment())
// {
//     using var scope = app.Services.CreateScope();
//     var dbContext = scope.ServiceProvider.GetRequiredService<SalesManagerDbContext>();
//     dbContext.Database.Migrate();
// }

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
