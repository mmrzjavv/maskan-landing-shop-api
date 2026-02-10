# Maskan.landing Backend API

A comprehensive ASP.NET Core 9.0 Web API for Maskan Landing page management system, built with Clean Architecture principles.

## 🏗️ Architecture

- **Landing.Api** - Web API layer with Carter endpoints
- **Landing.Application** - Business logic and use cases
- **Landing.Domain** - Core entities and domain logic
- **Landing.Infrastructure** - Data access and external services
- **Landing.Test** - Unit and integration tests

## 🚀 Quick Start

### Prerequisites
- .NET 9.0 SDK
- PostgreSQL database
- MinIO (for file storage)

### Running the Application

```bash
# Clone the repository
git clone <repository-url>
cd landing-backend

# Restore dependencies
dotnet restore

# Update database
dotnet ef database update --project Landing.Infrastructure --startup-project Landing.Api

# Run the application
dotnet run --project Landing.Api
```

**Access Points:**
- API: `https://localhost:7004` | `http://localhost:5003`
- Swagger UI: `https://localhost:7004/swagger`
- API Documentation: `https://localhost:7004/scalar/v1`
- Health Check: `https://localhost:7004/health`

## 📋 Features

### Core Modules
- **Jobs Management** - Job postings, sections, and applications
- **Contact System** - Contact requests and inquiries
- **Content Management** - FAQs, guides, magazines, reviews
- **User Management** - Authentication and role-based authorization
- **Media Management** - File uploads and multimedia content
- **Social Networks** - Social media integration
- **Reports** - Analytics and reporting

### Key Features
- 🔐 JWT Authentication with role-based authorization
- 📊 Comprehensive health checks and monitoring
- 📝 Structured logging with Serilog
- 🗄️ Multi-database support (PostgreSQL, SQL Server, MySQL)
- 📁 MinIO integration for file storage
- 🔍 Advanced search and filtering
- 📄 API versioning and documentation
- 🐳 Docker containerization
- ✅ Comprehensive test coverage

## 🛠️ Technology Stack

- **Framework:** ASP.NET Core 9.0
- **Database:** PostgreSQL (primary), SQL Server, MySQL support
- **ORM:** Entity Framework Core 9.0
- **Authentication:** JWT Bearer tokens
- **Logging:** Serilog with multiple sinks
- **File Storage:** MinIO
- **API Documentation:** Swagger/OpenAPI, Scalar, ReDoc
- **Testing:** xUnit
- **Containerization:** Docker
- **Architecture:** Clean Architecture with CQRS

## 🔧 Configuration

Update `appsettings.json` with your configuration:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "your-database-connection-string"
  },
  "JwtKey": "your-jwt-secret-key",
  "LiaraStorage": {
    "EndpointUrl": "your-storage-endpoint",
    "BucketName": "your-bucket-name",
    "AccessKey": "your-access-key",
    "SecretKey": "your-secret-key"
  }
}
```

## 🐳 Docker

```bash
# Build and run with Docker
docker build -t maskan-landing .
docker run -p 8080:8080 maskan-landing
```

## 🧪 Testing

```bash
# Run all tests
dotnet test

# Run specific test project
dotnet test Landing.Test
```

## 📚 API Documentation

- **Swagger UI:** `/swagger`
- **Scalar Documentation:** `/scalar/v1`
- **ReDoc:** `/docs`
- **Health Check UI:** `/healthcheck-ui`

## 🔐 Authentication

The API uses JWT Bearer token authentication. Include the token in the Authorization header:

```
Authorization: Bearer <your-jwt-token>
```

## 📝 License

This project is licensed under the Maskan License.
