# Sales Manager - Frontend

Modern Angular 18 frontend application for the Sales Manager system, featuring a beautiful dark theme interface and comprehensive sales management features.

## 🚀 Quick Start

### Prerequisites
- **Node.js 18+** ([Download](https://nodejs.org/))
- **npm** (comes with Node.js)
- **Angular CLI 18+** (install globally: `npm install -g @angular/cli`)

### Installation

1. **Install dependencies**
   ```bash
   npm install
   ```

2. **Configure API URL** (if needed)
   
   Edit `src/app/core/config/api.config.ts`:
   ```typescript
   export const API_CONFIG = {
     baseUrl: 'http://localhost:5000/api' // Adjust port if your API is different
   };
   ```

3. **Start development server**
   ```bash
   npm start
   ```

4. **Access the application**
   
   Open your browser and navigate to: `http://localhost:4200`

## 🏗️ Project Structure

```
frontend/
├── src/
│   ├── app/
│   │   ├── core/                    # Core functionality
│   │   │   ├── config/              # Configuration files
│   │   │   ├── guards/               # Route guards
│   │   │   ├── interceptors/         # HTTP interceptors
│   │   │   ├── models/               # TypeScript interfaces/models
│   │   │   └── services/             # Core services
│   │   │
│   │   ├── features/                # Feature modules
│   │   │   ├── auth/                 # Authentication
│   │   │   │   └── login/            # Login component
│   │   │   ├── customers/            # Customer management
│   │   │   │   ├── customer-list/    # Customer list component
│   │   │   │   └── customer-form/   # Customer form component
│   │   │   ├── products/             # Product management
│   │   │   │   ├── product-list/     # Product list component
│   │   │   │   └── product-form/     # Product form component
│   │   │   ├── sales/                # Sales management
│   │   │   │   ├── sale-list/        # Sale list component
│   │   │   │   ├── sale-form/        # Sale form component
│   │   │   │   └── sale-detail/      # Sale detail component
│   │   │   ├── users/                # User management
│   │   │   │   └── user-list/        # User list component
│   │   │   └── dashboard/            # Dashboard
│   │   │       └── dashboard/        # Dashboard component
│   │   │
│   │   ├── shared/                   # Shared components
│   │   │   └── components/
│   │   │       ├── header/           # Header component
│   │   │       └── sidebar/          # Sidebar navigation
│   │   │
│   │   ├── app.component.ts          # Root component
│   │   └── app.routes.ts            # Application routes
│   │
│   ├── index.html                    # Main HTML file
│   ├── main.ts                       # Application entry point
│   └── styles.css                    # Global styles
│
├── angular.json                      # Angular configuration
├── package.json                      # Dependencies
└── tsconfig.json                     # TypeScript configuration
```

## 🎨 Features

### User Interface
- **Modern Dark Theme**: Beautiful dark mode with gradient backgrounds
- **Responsive Design**: Fully responsive layout for all screen sizes
- **Glassmorphism Effects**: Modern UI with subtle glass effects
- **Smooth Animations**: Transitions and hover effects
- **Custom Scrollbars**: Styled scrollbars matching the theme

### Functionality
- ✅ **Authentication**: JWT-based login with token management
- ✅ **Customer Management**: Full CRUD operations
- ✅ **Product Management**: Complete product catalog with stock tracking
- ✅ **Sales Management**: Create sales with multiple items, real-time calculations
- ✅ **User Management**: View and manage users (Admin only)
- ✅ **Dashboard**: Statistics and low stock alerts
- ✅ **Protected Routes**: Authentication guards
- ✅ **Error Handling**: Comprehensive error messages
- ✅ **Loading States**: Visual feedback during operations

## 🛠️ Development

### Available Scripts

- `npm start` - Start development server (default: `http://localhost:4200`)
- `npm run build` - Build for production
- `npm run watch` - Build and watch for changes
- `npm test` - Run unit tests

### Development Server

The development server runs on `http://localhost:4200` by default. It supports:
- **Hot Module Replacement (HMR)**: Automatic page refresh on file changes
- **Source Maps**: Easy debugging in browser DevTools
- **Proxy Configuration**: Can be configured for API proxying

## 📦 Build for Production

```bash
npm run build
```

The production build will be generated in the `dist/sales-manager-frontend` directory.

### Build Options

- `npm run build` - Production build with optimizations
- `npm run build -- --configuration development` - Development build

## 🔧 Configuration

### API Configuration

The API base URL is configured in `src/app/core/config/api.config.ts`:

```typescript
export const API_CONFIG = {
  baseUrl: 'http://localhost:5000/api',
  endpoints: {
    auth: '/auth',
    users: '/users',
    customers: '/customers',
    products: '/products',
    sales: '/sales'
  }
};
```

### Styling

Global styles are defined in `src/styles.css` using CSS variables for theming:

```css
:root {
  --primary: #5b21b6;
  --bg-primary: #0a0e27;
  --text-primary: #f8fafc;
  /* ... more variables */
}
```

## 🔐 Authentication

The application uses JWT tokens for authentication:

1. User logs in via `/login`
2. Token is stored in `localStorage`
3. HTTP interceptor automatically adds token to all API requests
4. Auth guard protects routes requiring authentication
5. Token expiration is handled automatically

## 📱 Responsive Design

The application is fully responsive and works on:
- **Desktop**: Full feature set with sidebar navigation
- **Tablet**: Optimized layout with collapsible sidebar
- **Mobile**: Stacked layout with bottom navigation

## 🧪 Testing

Run the test suite:

```bash
npm test
```

## 🐛 Troubleshooting

### CORS Errors

If you encounter CORS errors, ensure:
1. Backend CORS is configured to allow `http://localhost:4200`
2. API URL in `api.config.ts` matches your backend URL

### Build Errors

If build fails:
1. Delete `node_modules` and `package-lock.json`
2. Run `npm install` again
3. Clear Angular cache: `ng cache clean`

### Port Already in Use

If port 4200 is in use:
```bash
ng serve --port 4201
```

## 📚 Dependencies

### Main Dependencies
- **@angular/core**: ^18.0.0
- **@angular/router**: ^18.0.0
- **@angular/forms**: ^18.0.0
- **rxjs**: ~7.8.0

### Development Dependencies
- **@angular/cli**: ^18.0.0
- **@angular/compiler-cli**: ^18.0.0
- **typescript**: ~5.4.0

## 🎯 Best Practices

- **Standalone Components**: All components are standalone for better tree-shaking
- **Type Safety**: Full TypeScript coverage
- **Reactive Forms**: Using Angular reactive forms where appropriate
- **Service Layer**: Business logic in services, not components
- **Error Handling**: Centralized error handling
- **Loading States**: User feedback for all async operations

## 📄 License

This project is part of the Sales Manager system and follows the same license as the main project.

---

For backend documentation, see the main [README.md](../README.md).
