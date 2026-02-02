# Sales Manager

A complete sales management system built with **.NET 9** and **Angular 18**, following Clean Architecture principles with CQRS pattern. This full-stack application provides comprehensive features for managing customers, products, sales, and users with a modern, responsive web interface.

## 🏗️ Architecture

This project follows **Clean Architecture** principles with clear separation of concerns:

### Backend Structure
- **SalesManager.Domain**: Core business entities, domain events, and exceptions
- **SalesManager.Application**: Application logic, CQRS commands/queries, DTOs, interfaces, and validation behaviors
- **SalesManager.Infrastructure**: Data access layer (Entity Framework, repositories, configurations, mappings, external services)
- **SalesManager.Api**: REST API layer (controllers, middleware, filters, configuration)

### Frontend Structure
- **Angular 18**: Modern, standalone components architecture
- **Core Module**: Services, guards, interceptors, models, and configuration
- **Features Module**: Feature-specific components (auth, customers, products, sales, users, dashboard)
- **Shared Module**: Reusable components (header, sidebar)

### CQRS Implementation
- **Commands**: Handle write operations (Create, Update, Delete)
- **Queries**: Handle read operations (Get, List, Search, Filter)
- **Handlers**: Process commands and queries with business logic
- **Validators**: FluentValidation for request validation
- **Pipeline Behaviors**: Validation behavior for automatic request validation

## 🚀 Features

### Authentication & Authorization
- JWT-based authentication
- Role-based authorization (Admin, Seller)
- User registration and login
- Secure password hashing with BCrypt.Net-Next
- Protected routes with Angular guards
- HTTP interceptor for automatic token injection

### Customer Management
- Complete CRUD operations
- Customer contact information and address management
- Email uniqueness validation
- Active/inactive customer status
- Active customers filtering
- Responsive data tables

### Product Management
- Complete product catalog management
- Stock quantity tracking
- Low stock alerts and monitoring
- SKU management with uniqueness validation
- Product categories and brands
- Active/inactive product status
- Products are created as active by default
- Category caching for performance

### Sales Management
- Create sales with multiple items
- Automatic stock deduction
- Real-time total calculation (subtotal, discounts, taxes)
- Sales history by customer or user
- Date range filtering
- Sales total calculations
- Transaction management for data consistency
- Payment method selection
- Discount and tax management

### User Management
- User creation and management (Admin only)
- Role assignment
- Username and email uniqueness validation
- Active/inactive user status
- User listing with role display

### Dashboard
- Total customers count
- Total products count
- Low stock products alert
- Today's sales count
- Low stock products list

## 🛠️ Technologies

### Backend
- **.NET 9**: Latest .NET framework
- **Entity Framework Core 9**: ORM for database operations
- **SQL Server**: Primary database
- **MediatR**: CQRS pattern implementation
- **FluentValidation**: Request validation
- **AutoMapper**: Object-to-object mapping
- **JWT**: Authentication tokens
- **BCrypt.Net-Next**: Password hashing
- **Swagger/OpenAPI**: API documentation

### Frontend
- **Angular 18**: Modern web framework
- **TypeScript**: Type-safe JavaScript
- **RxJS**: Reactive programming
- **Standalone Components**: Modern Angular architecture
- **CSS Variables**: Theming and customization
- **Responsive Design**: Mobile-first approach

## 📊 Database Schema

### Users
- Id (uniqueidentifier, PK)
- Username (nvarchar(100), unique)
- PasswordHash (nvarchar(max))
- Email (nvarchar(200), unique)
- FullName (nvarchar(200))
- Role (nvarchar(50)) - "Admin" or "Seller"
- IsActive (bit, default: true)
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
- IsActive (bit, default: true)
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
- IsActive (bit, default: true)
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
- **.NET 9 SDK** ([Download](https://dotnet.microsoft.com/download))
- **SQL Server** (LocalDB, Express, or full instance)
- **Node.js 18+** and **npm** ([Download](https://nodejs.org/))
- **Angular CLI 18+** (install globally: `npm install -g @angular/cli`)
- **Visual Studio 2022** or **VS Code** (optional, for development)

### Backend Setup

1. **Clone the repository**
   ```bash
   git clone <your-repo-url>
   cd SalesManager
   ```

2. **Restore NuGet packages**
   ```bash
   dotnet restore
   ```

3. **Update connection string**
   
   Edit `src/SalesManager.Api/appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=SalesManagerDb;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"
     }
   }
   ```

4. **Run database migrations**
   ```bash
   dotnet ef database update --project src/SalesManager.Infrastructure --startup-project src/SalesManager.Api
   ```

5. **Run the API**
   ```bash
   dotnet run --project src/SalesManager.Api
   ```

6. **Access Swagger UI**
   
   Open your browser and navigate to: `http://localhost:5000/swagger` or `https://localhost:5001/swagger`

### Frontend Setup

1. **Navigate to frontend directory**
   ```bash
   cd frontend
   ```

2. **Install dependencies**
   ```bash
   npm install
   ```

3. **Configure API URL** (if needed)
   
   Edit `src/app/core/config/api.config.ts`:
   ```typescript
   export const API_CONFIG = {
     baseUrl: 'http://localhost:5000/api' // Adjust port if needed
   };
   ```

4. **Start development server**
   ```bash
   npm start
   ```

5. **Access the application**
   
   Open your browser and navigate to: `http://localhost:4200`

### Default Credentials

After running migrations, you can use the default user:
- **Username**: `darleidhein`
- **Password**: `123`

## 🔧 Configuration

### JWT Settings

Configure JWT in `src/SalesManager.Api/appsettings.json`:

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

**Important**: Change the JWT key in production!

### CORS Settings

The API is configured to accept requests from:
- `http://localhost:4200` (Angular default)
- `http://localhost:3000` (React default)
- `http://localhost:5173` (Vite default)

Configure in `src/SalesManager.Api/Configuration/CorsConfiguration.cs`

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
- `GET /api/customers/active` - Get active customers only
- `GET /api/customers/{id}` - Get customer by ID
- `POST /api/customers` - Create new customer
- `PUT /api/customers/{id}` - Update customer
- `DELETE /api/customers/{id}` - Delete customer

### Products
- `GET /api/products` - Get all products
- `GET /api/products/active` - Get active products only
- `GET /api/products/low-stock` - Get low stock products
- `GET /api/products/categories` - Get product categories (cached)
- `GET /api/products/{id}` - Get product by ID
- `POST /api/products` - Create new product (defaults to active)
- `PUT /api/products/{id}` - Update product
- `DELETE /api/products/{id}` - Delete product

### Sales
- `GET /api/sales` - Get all sales (includes customer and user data)
- `GET /api/sales/{id}` - Get sale by ID with items
- `GET /api/sales/customer/{customerId}` - Get sales by customer
- `GET /api/sales/user/{userId}` - Get sales by user
- `GET /api/sales/date-range?startDate={date}&endDate={date}` - Get sales by date range
- `POST /api/sales` - Create new sale (with transaction)
- `PUT /api/sales/{id}` - Update sale
- `DELETE /api/sales/{id}` - Delete sale
- `GET /api/sales/total-amount` - Get total sales amount

## 🔐 Authentication

All endpoints except `/api/auth/login` and `/api/auth/register` require a valid JWT token. Include the token in the Authorization header:

```
Authorization: Bearer <your-jwt-token>
```

The Angular frontend automatically includes the token in all requests via the HTTP interceptor.

## 📦 Project Structure

```
SalesManager/
├── src/
│   ├── SalesManager.Api/              # Web API layer
│   │   ├── Controllers/                # API controllers
│   │   ├── Configuration/              # CORS, JWT, Swagger config
│   │   ├── Filters/                    # Exception filters
│   │   ├── Middlewares/                # Global exception handler
│   │   ├── Program.cs                  # Application startup
│   │   └── appsettings.json            # Configuration
│   │
│   ├── SalesManager.Application/       # Application layer
│   │   ├── Commands/                   # CQRS Commands
│   │   │   ├── Auth/                   # Authentication commands
│   │   │   ├── Customers/              # Customer commands
│   │   │   ├── Products/                # Product commands
│   │   │   ├── Sales/                   # Sale commands
│   │   │   └── Users/                   # User commands
│   │   ├── Queries/                    # CQRS Queries
│   │   │   ├── Customers/              # Customer queries
│   │   │   ├── Products/                # Product queries
│   │   │   ├── Sales/                   # Sale queries
│   │   │   └── Users/                  # User queries
│   │   ├── Behaviors/                  # Pipeline behaviors
│   │   ├── Common/                     # Shared utilities
│   │   ├── DTOs/                       # Data transfer objects
│   │   └── Interfaces/                 # Repository interfaces
│   │
│   ├── SalesManager.Domain/            # Domain layer
│   │   ├── Entities/                   # Domain entities
│   │   ├── Common/                     # BaseEntity
│   │   ├── DomainEvents/              # Domain events
│   │   └── Exceptions/                 # Domain exceptions
│   │
│   └── SalesManager.Infrastructure/     # Infrastructure layer
│       ├── Configurations/            # EF Core configurations
│       ├── DbContext/                  # DbContext
│       ├── Repositories/               # Repository implementations
│       ├── Mappings/                   # AutoMapper profiles
│       ├── ExternalServices/          # External services (JWT)
│       ├── Migrations/                 # EF Core migrations
│       └── DependencyInjection.cs     # Service registration
│
├── frontend/                           # Angular frontend
│   ├── src/
│   │   ├── app/
│   │   │   ├── core/                   # Core services, guards, interceptors
│   │   │   ├── features/               # Feature modules
│   │   │   │   ├── auth/                # Authentication
│   │   │   │   ├── customers/          # Customer management
│   │   │   │   ├── products/            # Product management
│   │   │   │   ├── sales/               # Sales management
│   │   │   │   ├── users/               # User management
│   │   │   │   └── dashboard/           # Dashboard
│   │   │   └── shared/                 # Shared components
│   │   ├── index.html
│   │   ├── main.ts
│   │   └── styles.css
│   ├── angular.json
│   └── package.json
│
├── tests/
│   └── SalesManager.Tests/             # Unit tests
│
└── README.md
```

## 🧪 Testing

### Backend Tests

Run the tests using:
```bash
dotnet test
```

### Frontend Tests

Run Angular tests:
```bash
cd frontend
npm test
```

## 🔄 Development Workflow

1. **Make changes to your code**
2. **Build the solution**: `dotnet build`
3. **Run tests**: `dotnet test`
4. **Create migrations** (if needed):
   ```bash
   dotnet ef migrations add <MigrationName> --project src/SalesManager.Infrastructure --startup-project src/SalesManager.Api
   ```
5. **Update database**:
   ```bash
   dotnet ef database update --project src/SalesManager.Infrastructure --startup-project src/SalesManager.Api
   ```
6. **Run backend**: `dotnet run --project src/SalesManager.Api`
7. **Run frontend**: `cd frontend && npm start`

## 🎨 Frontend Features

- **Modern Dark Theme**: Beautiful dark mode interface with gradient backgrounds
- **Responsive Design**: Works seamlessly on desktop, tablet, and mobile
- **Real-time Updates**: Live calculations for sales totals
- **Form Validation**: Client-side validation with user-friendly error messages
- **Loading States**: Visual feedback during API calls
- **Error Handling**: Comprehensive error handling and display
- **Protected Routes**: Authentication guards for secure navigation
- **JWT Token Management**: Automatic token refresh and storage

## 📈 Performance Optimizations

- **Query Optimization**: Optimized queries with projections for list operations
- **Caching**: Product categories cached in memory for faster access
- **Transaction Management**: Explicit transactions for data consistency
- **No Tracking**: AsNoTracking() for read-only queries
- **Eager Loading**: Strategic use of Include() for related data

## 🔒 Security Features

- **JWT Authentication**: Secure token-based authentication
- **Password Hashing**: BCrypt for secure password storage
- **Role-Based Authorization**: Admin and Seller roles
- **Input Validation**: FluentValidation on backend, Angular validators on frontend
- **CORS Configuration**: Controlled cross-origin resource sharing
- **SQL Injection Protection**: Entity Framework parameterized queries

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 👨‍💻 Author

Created with ❤️ using Clean Architecture, CQRS pattern, and modern web development best practices.

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📚 Additional Resources

- [.NET 9 Documentation](https://learn.microsoft.com/en-us/dotnet/)
- [Angular Documentation](https://angular.io/docs)
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
- [MediatR Documentation](https://github.com/jbogard/MediatR)
- [FluentValidation Documentation](https://docs.fluentvalidation.net/)

---

**Note**: This is a study project demonstrating Clean Architecture, CQRS, and modern full-stack development practices.
