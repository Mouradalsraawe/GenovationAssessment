# Genovation Assessment - Full Stack Application

A full-stack web application demonstrating CRUD operations with role-based authentication, built with **ASP.NET Core 9** and **Angular 19**.

---

## 📋 Table of Contents

- [Tech Stack](#-tech-stack)
- [Features](#-features)
- [Prerequisites](#-prerequisites)
- [Getting Started](#-getting-started)
  - [Backend Setup](#backend-setup)
  - [Frontend Setup](#frontend-setup)
- [Default Credentials](#-default-credentials)
- [API Documentation](#-api-documentation)
- [Running Tests](#-running-tests)
- [Project Structure](#-project-structure)
- [Architecture](#-architecture)

---

## 🛠 Tech Stack

### Backend
| Technology | Version | Purpose |
|------------|---------|---------|
| .NET | 9.0 | Runtime |
| ASP.NET Core Web API | 9.0 | REST API Framework |
| Entity Framework Core | 9.0 | ORM |
| SQLite | - | Database |
| JWT Bearer | 9.0 | Authentication |
| Swashbuckle | 7.2.0 | Swagger/OpenAPI |
| xUnit | 2.9.2 | Unit Testing |
| Moq | 4.20.72 | Mocking Framework |
| FluentAssertions | 8.0.1 | Test Assertions |

### Frontend
| Technology | Version | Purpose |
|------------|---------|---------|
| Angular | 19 | Frontend Framework |
| TypeScript | 5.6 | Programming Language |
| PrimeNG | 19 | UI Component Library |
| RxJS | 7.8 | Reactive Programming |

---

## ✨ Features

### Authentication & Authorization
- ✅ JWT-based authentication
- ✅ Role-based access control (Admin/User)
- ✅ Secure password hashing (HMACSHA512)
- ✅ Token expiration handling

### Product Management (CRUD)
- ✅ Create products (Admin only)
- ✅ Read/List all products (All authenticated users)
- ✅ Update products (Admin only)
- ✅ Delete products (Admin only)

### User Management (CRUD)
- ✅ Create users (Admin only)
- ✅ Read/List all users (Admin only)
- ✅ Update users (Admin: any user, User: own profile)
- ✅ Delete users (Admin only)

### Frontend Features
- ✅ Modern responsive UI with PrimeNG
- ✅ Reactive form validation
- ✅ Role-based navigation
- ✅ Profile management
- ✅ Real-time password strength indicator

---

## 📦 Prerequisites

Before running this application, ensure you have installed:

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Node.js](https://nodejs.org/) (v18 or higher)
- [Angular CLI](https://angular.io/cli) (v19)

```bash
# Verify installations
dotnet --version    # Should show 9.x.x
node --version      # Should show v18.x.x or higher
ng version          # Should show Angular CLI 19.x.x
```

---

## 🚀 Getting Started

### Backend Setup

1. **Navigate to the API project:**
   ```bash
   cd Genovation.Assessment.Api
   ```

2. **Restore dependencies:**
   ```bash
   dotnet restore
   ```

3. **Run the application:**
   ```bash
   dotnet run
   ```

4. **Access the API:**
   - Swagger UI: http://localhost:5198
   - API Base URL: http://localhost:5198/api

> **Note:** The database (SQLite) is automatically created and seeded with default users on first run.

### Frontend Setup

1. **Navigate to the frontend project:**
   ```bash
   cd frontend
   ```

2. **Install dependencies:**
   ```bash
   npm install
   ```

3. **Run the development server:**
   ```bash
   ng serve
   ```

4. **Access the application:**
   - Frontend: http://localhost:4200

### Running Both Together

**Terminal 1 (Backend):**
```bash
cd Genovation.Assessment.Api
dotnet run
```

**Terminal 2 (Frontend):**
```bash
cd frontend
ng serve
```

---

## 🔐 Default Credentials

The application is seeded with two default users:

| Role | Username | Password | Access Level |
|------|----------|----------|--------------|
| **Admin** | `admin` | `Admin123!` | Full access to all features |
| **User** | `user` | `User123!` | Read products, manage own profile |

### Role Permissions Matrix

| Feature | Admin | User |
|---------|:-----:|:----:|
| View Products | ✅ | ✅ |
| Create Products | ✅ | ❌ |
| Edit Products | ✅ | ❌ |
| Delete Products | ✅ | ❌ |
| View All Users | ✅ | ❌ |
| Create Users | ✅ | ❌ |
| Edit Any User | ✅ | ❌ |
| Delete Users | ✅ | ❌ |
| View Own Profile | ✅ | ✅ |
| Edit Own Profile | ✅ | ✅ |

---

## 📚 API Documentation

### Swagger UI
Once the backend is running, access the interactive API documentation at:
- **URL:** http://localhost:5198

### API Endpoints

#### Authentication
| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| POST | `/api/auth/register` | Register new user (User role) | Public |
| POST | `/api/auth/register-admin` | Register user with any role | Admin |
| POST | `/api/auth/login` | Login and get JWT token | Public |

#### Products
| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/api/products` | Get all products | Admin, User |
| GET | `/api/products/{id}` | Get product by ID | Admin, User |
| POST | `/api/products` | Create product | Admin |
| PUT | `/api/products/{id}` | Update product | Admin |
| DELETE | `/api/products/{id}` | Delete product | Admin |

#### Users
| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/api/users` | Get all users | Admin |
| GET | `/api/users/{id}` | Get user by ID | Admin, Owner |
| PUT | `/api/users/{id}` | Update user | Admin, Owner |
| DELETE | `/api/users/{id}` | Delete user | Admin |

### Standard API Response Format

All API endpoints return a consistent response format:

```json
{
  "success": true,
  "message": "Request completed successfully",
  "data": { ... },
  "timestamp": "2024-01-15T10:30:00Z"
}
```

**Error Response:**
```json
{
  "success": false,
  "message": "Validation failed",
  "error": {
    "code": "VALIDATION_ERROR",
    "details": {
      "email": ["Invalid email format"],
      "password": ["Password must be at least 6 characters"]
    }
  },
  "timestamp": "2024-01-15T10:30:00Z"
}
```

**Error Codes:**
| Code | HTTP Status | Description |
|------|-------------|-------------|
| `BAD_REQUEST` | 400 | Invalid request data |
| `VALIDATION_ERROR` | 400 | Form validation failed |
| `UNAUTHORIZED` | 401 | Invalid or missing token |
| `FORBIDDEN` | 403 | Insufficient permissions |
| `NOT_FOUND` | 404 | Resource not found |
| `CONFLICT` | 409 | Resource already exists |
| `INTERNAL_ERROR` | 500 | Server error |

### Using the API with cURL

```bash
# Login
curl -X POST http://localhost:5198/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"Admin123!"}'

# Get Products (with token)
curl -X GET http://localhost:5198/api/products \
  -H "Authorization: Bearer YOUR_JWT_TOKEN"

# Create Product (Admin only)
curl -X POST http://localhost:5198/api/products \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"name":"New Product","description":"Description","price":29.99}'
```

---

## 🧪 Running Tests

### Backend Unit Tests

The project includes **68 comprehensive unit tests** covering services and controllers.

```bash
# Run all tests
dotnet test

# Run tests with detailed output
dotnet test --verbosity normal

# Run tests with coverage (requires coverlet)
dotnet test --collect:"XPlat Code Coverage"
```

### Test Categories

| Test Class | Tests | Coverage |
|------------|-------|----------|
| ProductServiceTests | 12 | CRUD operations |
| UserServiceTests | 18 | Auth, CRUD, validation |
| ProductsControllerTests | 13 | HTTP responses |
| UsersControllerTests | 13 | Role-based access |
| AuthControllerTests | 12 | Registration, Login |

### Sample Test Output
```
Test summary: total: 68, failed: 0, succeeded: 68, skipped: 0
```

---

## 📁 Project Structure

```
GenovationAssessment/
├── 📂 Genovation.Assessment.Api/          # ASP.NET Core Web API
│   ├── Controllers/
│   │   ├── AuthController.cs              # Authentication endpoints
│   │   ├── ProductsController.cs          # Product CRUD endpoints
│   │   └── UsersController.cs             # User CRUD endpoints
│   ├── Program.cs                         # Application entry point
│   └── appsettings.json                   # Configuration
│
├── 📂 Genovation.Assessment.Application/  # Business Logic Layer
│   ├── Dtos/
│   │   ├── ProductDtos.cs                 # Product DTOs
│   │   └── UserDtos.cs                    # User DTOs
│   ├── Interfaces/
│   │   ├── IProductService.cs
│   │   └── IUserService.cs
│   └── Services/
│       ├── ProductService.cs              # Product business logic
│       └── UserService.cs                 # User business logic
│
├── 📂 Genovation.Assessment.Infrastructure/ # Data Access Layer
│   ├── Data/
│   │   └── AppDbContext.cs                # EF Core DbContext
│   ├── Entities/
│   │   ├── Product.cs                     # Product entity
│   │   └── User.cs                        # User entity
│   ├── Migrations/                        # EF Core migrations
│   └── Repositories/
│       └── GenericRepository.cs           # Generic repository pattern
│
├── 📂 Genovation.Assessment.Tests/        # Unit Tests
│   ├── Controllers/
│   │   ├── AuthControllerTests.cs
│   │   ├── ProductsControllerTests.cs
│   │   └── UsersControllerTests.cs
│   └── Services/
│       ├── ProductServiceTests.cs
│       └── UserServiceTests.cs
│
├── 📂 frontend/                           # Angular Application
│   └── src/
│       └── app/
│           ├── components/
│           │   └── layout/                # Shared layout component
│           ├── guards/
│           │   ├── auth.guard.ts          # Authentication guard
│           │   └── admin.guard.ts         # Admin role guard
│           ├── interceptors/
│           │   └── auth.interceptor.ts    # JWT interceptor
│           ├── models/                    # TypeScript interfaces
│           ├── pages/
│           │   ├── dashboard/             # Dashboard page
│           │   ├── login/                 # Login page
│           │   ├── products/              # Products CRUD page
│           │   ├── profile/               # User profile page
│           │   ├── register/              # Registration page
│           │   └── users/                 # User management (Admin)
│           └── services/                  # Angular services
│
└── 📄 README.md                           # This file
```

---

## 🏗 Architecture

### Backend Architecture

The backend follows **Clean Architecture** principles with three layers:

```
┌─────────────────────────────────────────────────────────────┐
│                      API Layer                               │
│  (Controllers, Middleware, Configuration)                    │
├─────────────────────────────────────────────────────────────┤
│                   Application Layer                          │
│  (Services, DTOs, Interfaces, Business Logic)               │
├─────────────────────────────────────────────────────────────┤
│                 Infrastructure Layer                         │
│  (DbContext, Entities, Repositories, Migrations)            │
└─────────────────────────────────────────────────────────────┘
```

### Authentication Flow

```
┌──────────┐     ┌──────────┐     ┌──────────┐     ┌──────────┐
│  Client  │────▶│  Login   │────▶│  Verify  │────▶│  Return  │
│          │     │ Request  │     │ Password │     │   JWT    │
└──────────┘     └──────────┘     └──────────┘     └──────────┘
                                                         │
┌──────────┐     ┌──────────┐     ┌──────────┐          │
│  Access  │◀────│ Validate │◀────│  Send    │◀─────────┘
│ Resource │     │   JWT    │     │  Token   │
└──────────┘     └──────────┘     └──────────┘
```

---

## 📝 Configuration

### Backend Configuration (appsettings.json)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=assessment.db"
  },
  "Jwt": {
    "Key": "your-secret-key-min-32-characters",
    "Issuer": "GenovationAssessment",
    "Audience": "GenovationAssessment",
    "ExpiresMinutes": "60"
  }
}
```

### Frontend Configuration (environment.ts)

```typescript
export const environment = {
  production: false,
  apiUrl: 'http://localhost:5198/api'
};
```

---

## 🤝 Support

If you encounter any issues or have questions:

1. Check the Swagger documentation at http://localhost:5198
2. Ensure all prerequisites are installed
3. Verify the backend is running before starting the frontend
4. Check browser console for frontend errors

---

## 📄 License

This project is created for assessment purposes.

