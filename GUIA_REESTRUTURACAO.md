# 🎯 Guia de Reestruturação - Clean Architecture

## ✅ O QUE JÁ FOI FEITO

### 1. **Application Layer** - Estrutura Base Criada ✅
- ✅ DTOs movidos para `Application/DTOs/`
- ✅ Interfaces movidas para `Application/Interfaces/`
- ✅ Behaviors movidos para `Application/Behaviors/`
- ✅ Commands/Queries Customers completos
- ✅ Commands Auth completos
- ✅ PagedResult movido para `Application/Common/`

### 2. **Domain Layer** - Estrutura Criada ✅
- ✅ Exceptions criadas
- ✅ DomainEvents criadas
- ✅ Entities já existiam
- ✅ Common (BaseEntity) já existia

### 3. **Infrastructure Layer** - Iniciado ⏳
- ✅ DbContext movido para `Persistence/DbContext/`
- ⏳ Repositories precisam ser movidos e atualizados
- ⏳ Configurations precisam ser movidas
- ⏳ JwtService precisa ser movido para ExternalServices

### 4. **Referências de Projeto** - Atualizadas ✅
- ✅ Application.csproj criado
- ✅ Infrastructure.csproj atualizado
- ✅ Api.csproj atualizado

---

## 🚧 O QUE AINDA PRECISA SER FEITO

### 1. **Application - Commands/Queries Restantes**

Você precisa criar a mesma estrutura que foi feita para Customers, mas para:

#### **Products:**
```
Application/Commands/Products/
  ├─ CreateProduct/
  ├─ UpdateProduct/
  └─ DeleteProduct/

Application/Queries/Products/
  ├─ GetAllProducts/
  ├─ GetProductById/
  ├─ GetActiveProducts/
  └─ GetLowStockProducts/
```

#### **Sales:**
```
Application/Commands/Sales/
  ├─ CreateSale/
  ├─ UpdateSale/
  └─ DeleteSale/

Application/Queries/Sales/
  ├─ GetAllSales/
  ├─ GetSaleById/
  ├─ GetSalesByCustomer/
  ├─ GetSalesByUser/
  └─ GetSalesByDateRange/
```

#### **Users:**
```
Application/Commands/Users/
  ├─ CreateUser/
  ├─ UpdateUser/
  └─ DeleteUser/

Application/Queries/Users/
  ├─ GetAllUsers/
  └─ GetUserById/
```

**Como fazer:** Copie a estrutura de Customers e adapte para cada feature.

---

### 2. **Infrastructure - Reorganizar Arquivos**

#### **Mover Configurations:**
```bash
# De:
src/SalesManager.Infrastructure/Data/Configurations/

# Para:
src/SalesManager.Infrastructure/Persistence/Configurations/
```

#### **Mover Repositories:**
```bash
# De:
src/SalesManager.Infrastructure/Repositories/

# Para:
src/SalesManager.Infrastructure/Persistence/Repositories/
```

**IMPORTANTE:** Atualizar os namespaces e usar interfaces de `Application.Interfaces` ao invés de `Domain.Interfaces`.

#### **Mover Mappings:**
```bash
# De:
src/SalesManager.Infrastructure/Mappings/

# Para:
src/SalesManager.Infrastructure/Persistence/Mappings/
```

#### **Mover JwtService:**
```bash
# De:
src/SalesManager.Infrastructure/Services/JwtService.cs

# Para:
src/SalesManager.Infrastructure/ExternalServices/JwtService.cs
```

**IMPORTANTE:** Implementar `Application.Interfaces.IJwtService` ao invés de ser uma classe simples.

---

### 3. **Infrastructure - Criar DependencyInjection.cs**

Criar arquivo `src/SalesManager.Infrastructure/DependencyInjection.cs`:

```csharp
using Microsoft.Extensions.DependencyInjection;
using SalesManager.Application.Interfaces;
using SalesManager.Infrastructure.Persistence.DbContext;
using SalesManager.Infrastructure.Persistence.Repositories;
using SalesManager.Infrastructure.ExternalServices;
// ... outros usings

namespace SalesManager.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // DbContext
        services.AddDbContext<SalesManagerDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        // Repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ISaleRepository, SaleRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // External Services
        services.AddScoped<IJwtService, JwtService>();

        return services;
    }
}
```

---

### 4. **WebApi - Atualizar Controllers**

Atualizar todos os Controllers para usar Commands/Queries de `Application`:

**Exemplo (CustomersController):**
```csharp
using SalesManager.Application.Commands.Customers.CreateCustomer;
using SalesManager.Application.Queries.Customers.GetAllCustomers;
// ... outros usings

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly IMediator _mediator;

    public CustomersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<ActionResult<CustomerDto>> Create([FromBody] CreateCustomerDto dto)
    {
        var command = new CreateCustomerCommand
        {
            Name = dto.Name,
            Email = dto.Email,
            // ... outros campos
        };
        
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CustomerDto>>> GetAll()
    {
        var query = new GetAllCustomersQuery();
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}
```

---

### 5. **WebApi - Atualizar Program.cs**

```csharp
using SalesManager.Application.Behaviors;
using SalesManager.Infrastructure;
// ... outros usings

var builder = WebApplication.CreateBuilder(args);

// Application
builder.Services.AddMediatR(cfg => 
    cfg.RegisterServicesFromAssembly(typeof(Application.AssemblyReference).Assembly));

builder.Services.AddValidatorsFromAssembly(typeof(Application.AssemblyReference).Assembly);
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

// Infrastructure
builder.Services.AddInfrastructure(builder.Configuration);

// ... resto do código
```

**Criar arquivo `Application/AssemblyReference.cs`:**
```csharp
namespace SalesManager.Application;

public static class AssemblyReference
{
    // Apenas para referência de assembly
}
```

---

### 6. **Limpar Arquivos Antigos**

Depois de mover tudo, você pode deletar:
- `src/SalesManager.Api/Commands/`
- `src/SalesManager.Api/Handlers/`
- `src/SalesManager.Api/Validators/`
- `src/SalesManager.Api/Behaviors/`
- `src/SalesManager.Domain/DTOs/`
- `src/SalesManager.Domain/Interfaces/`
- `src/SalesManager.Infrastructure/Data/` (após mover tudo)

---

## 📋 CHECKLIST FINAL

- [ ] Criar Commands/Queries para Products
- [ ] Criar Commands/Queries para Sales
- [ ] Criar Commands/Queries para Users
- [ ] Mover Configurations para Persistence/Configurations
- [ ] Mover Repositories para Persistence/Repositories
- [ ] Atualizar Repositories para usar interfaces de Application
- [ ] Mover Mappings para Persistence/Mappings
- [ ] Mover JwtService para ExternalServices
- [ ] Implementar IJwtService no JwtService
- [ ] Criar DependencyInjection.cs na Infrastructure
- [ ] Atualizar todos os Controllers
- [ ] Atualizar Program.cs
- [ ] Criar AssemblyReference.cs na Application
- [ ] Compilar e corrigir erros
- [ ] Testar aplicação
- [ ] Deletar arquivos antigos

---

## 🎯 RESULTADO FINAL

Após completar, você terá:

✅ **Clean Architecture** rigorosa  
✅ **Separação clara** de responsabilidades  
✅ **Dependency Rule** respeitada  
✅ **Código organizado** por feature  
✅ **Fácil manutenção** e evolução  

---

**Boa sorte! 🚀**
