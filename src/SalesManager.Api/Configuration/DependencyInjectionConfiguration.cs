using FluentValidation;
using MediatR;
using SalesManager.Api.Behaviors;
using SalesManager.Domain.Interfaces;
using SalesManager.Infrastructure.Mappings;
using SalesManager.Infrastructure.Repositories;

namespace SalesManager.Api.Configuration;

public static class DependencyInjectionConfiguration
{
    public static IServiceCollection AddDependencyInjectionConfiguration(this IServiceCollection services)
    {
        // Add MediatR
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

        // Add MediatR Behaviors
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        // Add FluentValidation
        services.AddValidatorsFromAssembly(typeof(Program).Assembly);

        // Add AutoMapper
        services.AddAutoMapper(typeof(UserMappingProfile));

        // 🗄️ Add Memory Cache para otimizações
        services.AddMemoryCache();

        // Repository Registration
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ISaleRepository, SaleRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
