# Sales Manager API

A complete sales management system built with .NET 9 and Clean Architecture, featuring customer management, product inventory, sales processing, and user authentication with JWT.

## 🏗️ Architecture

This project follows Clean Architecture principles with CQRS pattern:

- **SalesManager.Domain**: Core business entities and interfaces
- **SalesManager.Infrastructure**: Data access, repositories, Entity Framework and Entity Type Configurations
- **SalesManager.Api**: REST API controllers, CQRS Commands/Queries/Handlers, and DTOs

### CQRS Implementation
- **Commands**: Handle write operations (Create, Update, Delete)
- **Queries**: Handle read operations (Get, List, Search)  
- **Handlers**: Process commands and queries with business logic
- **DTOs**: Data transfer objects for API communication

## 🚀 Features

### Authentication & Authorization
- JWT-based authentication
- Role-based authorization (Admin, Seller)
- User registration and login
- Secure password hashing with BCrypt

### Customer Management
- Create, read, update, delete customers
- Customer contact information and address management
- Email uniqueness validation
- Active/inactive customer status

### Product Management
- Complete product catalog management
- Stock quantity tracking
- Low stock alerts
- SKU management
- Product categories and brands
- Active/inactive product status

### Sales Management
- Create sales with multiple items
- Automatic stock deduction
- Sales history by customer or user
- Date range filtering
- Sales total calculations
- Transaction management for data consistency

### User Management
- User creation and management (Admin only)
- Role assignment
- Username and email uniqueness validation
- Active/inactive user status

## 🛠️ Technologies

- **.NET 9**: Latest .NET framework
- **Entity Framework Core 9**: ORM for database operations
- **SQL Server**: Primary database
- **JWT**: Authentication tokens
- **BCrypt**: Password hashing
- **Swagger**: API documentation
- **Clean Architecture**: Separation of concerns

## 📊 Database Schema

### Users
- Id (uniqueidentifier, PK)
- Username (nvarchar(100), unique)
- PasswordHash (nvarchar(max))
- Email (nvarchar(200), unique)
- FullName (nvarchar(200))
- Role (nvarchar(50)) - "Admin" or "Seller"
- IsActive (bit)
- CreatedAt (datetime2)
- UpdatedAt (datetime2)

### Customers
- Id (uniqueidentifier, PK)
- Name (nvarchar(200))
- Email (nvarchar(200), unique)
- Phone (nvarchar(20))
- Address (nvarchar(300))
- City (nvarchar(100))
- State (nvarchar(100))
- ZipCode (nvarchar(20))
- Country (nvarchar(100))
- IsActive (bit)
- CreatedAt (datetime2)
- UpdatedAt (datetime2)

### Products
- Id (uniqueidentifier, PK)
- Name (nvarchar(200))
- Description (nvarchar(500))
- Price (decimal(18,2))
- StockQuantity (int)
- Category (nvarchar(100))
- Brand (nvarchar(100))
- Sku (nvarchar(50), unique)
- IsActive (bit)
- MinStockLevel (decimal(18,2))
- CreatedAt (datetime2)
- UpdatedAt (datetime2)

### Sales
- Id (uniqueidentifier, PK)
- CustomerId (FK → Customers.Id)
- UserId (FK → Users.Id)
- TotalAmount (decimal(18,2))
- SaleDate (datetime2)
- Status (nvarchar(50)) - "Completed", "Cancelled", "Pending"
- Notes (nvarchar(1000))
- DiscountAmount (decimal(18,2))
- TaxAmount (decimal(18,2))
- PaymentMethod (nvarchar(50))
- CreatedAt (datetime2)
- UpdatedAt (datetime2)

### SaleItems
- Id (uniqueidentifier, PK)
- SaleId (FK → Sales.Id)
- ProductId (FK → Products.Id)
- Quantity (int)
- UnitPrice (decimal(18,2))
- TotalPrice (decimal(18,2))
- DiscountAmount (decimal(18,2))
- CreatedAt (datetime2)
- UpdatedAt (datetime2)

## 🚀 Getting Started

### Prerequisites
- .NET 9 SDK
- SQL Server (LocalDB or full instance)
- Visual Studio 2022 or VS Code

### Installation

1. **Clone the repository**
   ```bash
   git clone <your-repo-url>
   cd SalesManager
   ```

2. **Restore packages**
   ```bash
   dotnet restore
   ```

3. **Update connection string**
   
   Edit `src/SalesManager.Api/appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=SalesManagerDb;Trusted_Connection=true;MultipleActiveResultSets=true"
     }
   }
   ```

4. **Run database migrations**
   ```bash
   dotnet ef database update --project src/SalesManager.Infrastructure --startup-project src/SalesManager.Api
   ```

5. **Run the application**
   ```bash
   dotnet run --project src/SalesManager.Api
   ```

6. **Access Swagger UI**
   
   Open your browser and navigate to: `https://localhost:7xxx/swagger` (port may vary)

## 🔧 Configuration

### JWT Settings

Configure JWT in `appsettings.json`:

```json
{
  "JwtSettings": {
    "Key": "your-super-secret-key-here-that-is-at-least-32-characters-long",
    "Issuer": "SalesManagerApi",
    "Audience": "SalesManagerClient",
    "ExpiryMinutes": 60
  }
}
```

### CORS Settings

The API is configured to accept requests from:
- `http://localhost:3000` (React default)
- `http://localhost:5173` (Vite default)

## 📝 API Endpoints

### Authentication
- `POST /api/auth/login` - User login
- `POST /api/auth/register` - User registration
- `GET /api/auth/me` - Get current user info

### Users (Admin only)
- `GET /api/users` - Get all users
- `GET /api/users/{id}` - Get user by ID
- `POST /api/users` - Create new user
- `PUT /api/users/{id}` - Update user
- `DELETE /api/users/{id}` - Delete user

### Customers
- `GET /api/customers` - Get all customers
- `GET /api/customers/active` - Get active customers
- `GET /api/customers/{id}` - Get customer by ID
- `POST /api/customers` - Create new customer
- `PUT /api/customers/{id}` - Update customer
- `DELETE /api/customers/{id}` - Delete customer

### Products
- `GET /api/products` - Get all products
- `GET /api/products/active` - Get active products
- `GET /api/products/low-stock` - Get low stock products
- `GET /api/products/{id}` - Get product by ID
- `POST /api/products` - Create new product
- `PUT /api/products/{id}` - Update product
- `DELETE /api/products/{id}` - Delete product

### Sales
- `GET /api/sales` - Get all sales
- `GET /api/sales/{id}` - Get sale by ID
- `GET /api/sales/customer/{customerId}` - Get sales by customer
- `GET /api/sales/user/{userId}` - Get sales by user
- `GET /api/sales/date-range` - Get sales by date range
- `POST /api/sales` - Create new sale
- `PUT /api/sales/{id}` - Update sale
- `DELETE /api/sales/{id}` - Delete sale
- `GET /api/sales/total-amount` - Get total sales amount

## 🔐 Authentication

All endpoints except login and register require a valid JWT token. Include the token in the Authorization header:

```
Authorization: Bearer <your-jwt-token>
```

## 📦 Project Structure

```
SalesManager/
├── src/
│   ├── SalesManager.Api/           # Web API layer
│   │   ├── Controllers/            # API controllers
│   │   ├── Commands/              # CQRS Commands
│   │   │   ├── Auth/              # Authentication commands
│   │   │   └── Customers/         # Customer commands
│   │   ├── Handlers/              # CQRS Command/Query handlers
│   │   │   ├── Auth/              # Auth handlers
│   │   │   └── Customers/         # Customer handlers
│   │   ├── Program.cs             # Application startup
│   │   └── appsettings.json       # Configuration
│   ├── SalesManager.Domain/        # Core domain layer
│   │   ├── Entities/              # Domain entities
│   │   ├── Interfaces/            # Repository interfaces
│   │   ├── DTOs/                  # Data transfer objects
│   │   └── Common/                # Shared domain logic
│   └── SalesManager.Infrastructure/ # Data access layer
│       ├── Data/                  # DbContext and configurations
│       │   └── Configurations/    # Entity Type Configurations
│       ├── Repositories/          # Repository implementations
│       ├── Mappings/              # Entity-DTO mappings
│       ├── Services/              # Infrastructure services (JWT)
│       └── Migrations/            # EF Core migrations
├── tests/
│   └── SalesManager.Tests/        # Unit tests
└── README.md
```

## 🧪 Testing

Run the tests using:

```bash
dotnet test
```

## 🔄 Development Workflow

1. Make changes to your code
2. Build the solution: `dotnet build`
3. Run tests: `dotnet test`
4. Create migrations (if needed): `dotnet ef migrations add <MigrationName> --project src/SalesManager.Infrastructure --startup-project src/SalesManager.Api`
5. Update database: `dotnet ef database update --project src/SalesManager.Infrastructure --startup-project src/SalesManager.Api`

## 📈 Future Enhancements

- Add caching with Redis
- Implement logging with Serilog
- Add health checks
- Implement email notifications
- Add file upload for product images
- Implement audit trails
- Add reporting and analytics endpoints
- Implement real-time notifications with SignalR

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests for new functionality
5. Ensure all tests pass
6. Submit a pull request

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 👨‍💻 Author

Created with ❤️ using Clean Architecture and .NET best practices.