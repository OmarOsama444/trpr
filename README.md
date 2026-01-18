# Graduation Project Backend

A modern, scalable microservices-based backend architecture for a graduation project, built with .NET 8, featuring modular design patterns, containerized services, and comprehensive identity management.

## 📋 Table of Contents

- [Architecture Overview](#architecture-overview)
- [Project Structure](#project-structure)
- [Technologies](#technologies)
- [Prerequisites](#prerequisites)
- [Getting Started](#getting-started)
- [Service Documentation](#service-documentation)
- [Configuration](#configuration)
- [Development](#development)
- [Docker Deployment](#docker-deployment)

## 🏗️ Architecture Overview

The project follows a **Modular Monolith** architecture with clear separation of concerns:

### Services

```
┌─────────────────────────────────────────────────────────┐
│                    API Gateway (Port 5000)              │
│              Kong / API Routing & Load Balancing        │
└─────────────────┬───────────────────────────────────────┘
                  │
        ┌─────────┴──────────┐
        │                    │
┌───────▼──────────┐  ┌──────▼──────────┐
│  Backend API     │  │   Other Services│
│  (Port 5001)     │  │                 │
│                  │  └─────────────────┘
│ ┌──────────────┐ │
│ │ Users Module │ │
│ │ (Modular)    │ │
│ └──────────────┘ │
└───────┬──────────┘
        │
    ┌───┴────────────────────────┬────────────┐
    │                            │            │
┌───▼──────────┐  ┌──────────────▼──┐  ┌─────▼────┐
│ PostgreSQL   │  │    Keycloak      │  │  Redis   │
│ (Port 15432) │  │ (Port 18080)     │  │(6379)    │
└──────────────┘  └──────────────────┘  └──────────┘
```

### Layered Architecture (Per Module)

Each module follows a **Clean Architecture** pattern:

```
Module/
├── Core/
│   ├── Domain          → Entities, Value Objects, Aggregates
│   └── Application     → Use Cases, Handlers, DTOs
├── External/
│   ├── Persistence     → Repository Implementations, DB Context
│   ├── Infrastructure  → External Services, Integrations
│   └── Presentation    → Controllers, Request/Response Models
└── Tests              → Unit & Integration Tests
```

## 📁 Project Structure

```
Graduation-Project-Backend/
├── Backend/                          # Main Backend Service
│   ├── Common/                       # Shared Cross-Cutting Concerns
│   │   ├── Common.Application/       # Shared application services
│   │   └── Common.Presentation/      # Shared presentation/middleware
│   ├── Modules/                      # Feature Modules
│   │   └── Users/                    # Users Module (Modular Example)
│   │       ├── src/
│   │       │   ├── Core/             # Business Logic
│   │       │   │   ├── Modules.Users.Domain/
│   │       │   │   └── Modules.Users.Application/
│   │       │   └── External/         # Infrastructure Layer
│   │       │       ├── Modules.Users.Persistence/
│   │       │       ├── Modules.Users.Infrastructure/
│   │       │       └── Modules.Users.Presentation/
│   ├── Web/                          # Web API
│   │   └── Api/                      # Main API Entry Point (Port 8080)
│   ├── Dockerfile                    # Backend Service Container
│   ├── Project.sln                   # Solution File
│   └── global.json                   # .NET SDK Configuration
│
├── Gateway/                          # API Gateway Service
│   ├── src/
│   │   ├── Core/
│   │   ├── External/
│   │   └── Web/
│   ├── Dockerfile                    # Gateway Container
│   └── Project.sln
│
├── containers/                       # Docker Volume Mounts
│   ├── postgresql/                   # PostgreSQL Data
│   │   ├── data/                     # Main Database
│   │   └── identity_data/            # Identity Database
│   ├── keycloak/                     # Keycloak Data
│   │   └── data/
│   └── redis/                        # Redis Data
│       └── data/
│
├── files/                            # Static Files & Imports
│   └── realm-export.json             # Keycloak Realm Configuration
│
├── docker-compose.yaml               # Service Orchestration
├── .env                              # Environment Variables (Local)
└── README.md                         # This File
```

## 🛠️ Technologies

### Backend Framework
- **Framework**: ASP.NET Core 8.0
- **Language**: C# 12
- **SDK**: .NET SDK 8.0

### Databases
- **Primary Database**: PostgreSQL 18+ (Main Application DB)
- **Identity Database**: PostgreSQL 18+ (Keycloak/Identity DB)
- **Cache**: Redis 7.0

### Identity & Authentication
- **Identity Provider**: Keycloak 26.3.2
- **Authentication**: OAuth 2.0 / OpenID Connect
- **JWT Tokens**: Bearer Token Support

### API Gateway
- **Type**: Kong / Custom Gateway Service
- **Port**: 5000 (External)

### Architecture Patterns
- **Modular Monolith**: Independent, deployable modules
- **Clean Architecture**: Domain-Driven Design principles
- **Dependency Injection**: Built-in .NET Core DI
- **Repository Pattern**: Data access abstraction
- **CQRS Ready**: Architecture supports CQRS pattern

### Infrastructure
- **Containerization**: Docker & Docker Compose
- **Orchestration**: Docker Compose
- **Logging**: Integrated with Middleware
- **Correlation IDs**: Request Tracing

## 📋 Prerequisites

- **Docker Desktop** (Recommended)
  - [Download Docker Desktop](https://www.docker.com/products/docker-desktop)
  - Includes Docker & Docker Compose
  
- **Or Standalone Installation**:
  - [Docker Engine](https://docs.docker.com/engine/install/)
  - [Docker Compose](https://docs.docker.com/compose/install/)
  - [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0)

- **Minimum Resources**:
  - 4GB RAM
  - 2 CPU Cores
  - 5GB Disk Space

## 🚀 Getting Started

### Option 1: Docker Compose (Recommended)

The simplest way to run the entire stack locally.

#### 1. Clone the Repository
```bash
git clone https://github.com/OmarOsama444/Graduation-Project-Backend.git
cd Graduation-Project-Backend
```

#### 2. Create Environment File
Create a `.env` file in the root directory:
```env
# Database
DB_HOST=trpr.database
DB_PORT=5432
DB_USER=postgres
DB_PASSWORD=postgres
DB_NAME=trpr

# Identity
IDENTITY_DB_HOST=trpr.identity.database
IDENTITY_DB_PORT=5432
IDENTITY_DB_USER=postgres
IDENTITY_DB_PASSWORD=postgres
IDENTITY_DB_NAME=trpr_identity

# Keycloak
KEYCLOAK_URL=http://trpr.identity:8080
KEYCLOAK_ADMIN=admin
KEYCLOAK_ADMIN_PASSWORD=admin

# Redis
REDIS_HOST=trpr.redis
REDIS_PORT=6379

# API
API_PORT=8080
GATEWAY_PORT=8080
```

#### 3. Start Services
```bash
docker-compose up -d
```

#### 4. Wait for Services to Initialize
```bash
# Check status
docker-compose ps

# Expected output:
# NAME              STATUS
# trpr.database     Up
# trpr.identity.database  Up
# trpr.identity     Up (port 18080)
# trpr.gateway      Up (port 5000)
# trpr.backend      Up (port 5001)
# trpr.redis        Up (port 6379)
```

#### 5. Access Services

| Service | URL | Credentials |
|---------|-----|-------------|
| API Gateway | `http://localhost:5000` | - |
| Backend API | `http://localhost:5001` | - |
| Keycloak Admin | `http://localhost:18080` | admin/admin |
| PostgreSQL (Main) | `localhost:15432` | postgres/postgres |
| PostgreSQL (Identity) | `localhost:25433` | postgres/postgres |
| Redis | `localhost:6379` | - |

#### 6. Stop Services
```bash
docker-compose down

# To also remove volumes (persistent data):
docker-compose down -v
```

### Option 2: Local Development Setup

For development without Docker.

#### 1. Install .NET SDK 8.0
```bash
# Windows (using chocolatey)
choco install dotnet-sdk-8.0

# Or download from: https://dotnet.microsoft.com/download/dotnet/8.0
```

#### 2. Setup Databases

**PostgreSQL** (Install locally or use Docker):
```bash
# Using Docker for just databases
docker run -d \
  --name postgres-main \
  -e POSTGRES_DB=trpr \
  -e POSTGRES_PASSWORD=postgres \
  -p 15432:5432 \
  postgres:latest

docker run -d \
  --name postgres-identity \
  -e POSTGRES_DB=trpr_identity \
  -e POSTGRES_PASSWORD=postgres \
  -p 25433:5432 \
  postgres:latest
```

**Redis**:
```bash
docker run -d \
  --name redis \
  -p 6379:6379 \
  redis:7.0-alpine
```

#### 3. Restore NuGet Packages
```bash
cd Backend
dotnet restore Project.sln
```

#### 4. Run Database Migrations
```bash
# If using Entity Framework Core
dotnet ef database update -p "Web/Api/Api.csproj"
```

#### 5. Start Backend API
```bash
cd Backend/Web/Api
dotnet run
# Or
dotnet watch run  # For auto-reload on changes
```

The API will be available at `http://localhost:5000`

## 📚 Service Documentation

### Backend API (`Backend/Web/Api`)

**Main Entry Point**: [Program.cs](Backend/Web/Api/Program.cs)

**Key Features**:
- RESTful API endpoints
- Middleware for logging, correlation IDs, exception handling
- Swagger/OpenAPI documentation
- Integration with Keycloak for authentication

**Endpoints**:
- Health Check: `GET /health`
- Swagger UI: `GET /swagger/ui`
- API Documentation: `GET /swagger/v1/swagger.json`

**Middleware**:
- `CorrelationIdMiddleware`: Tracks requests across services
- `ExceptionLocalizationMiddleware`: Localizes error messages
- `HeaderToClaimsMiddleware`: Extracts claims from headers
- `LogActionFilter`: Logs all API requests/responses

### Users Module (`Backend/Modules/Users`)

**Architecture**: Modular, independently deployable feature

**Layers**:

1. **Domain** (`src/Core/Domain`)
   - User entities
   - Business rules and invariants
   - Domain events

2. **Application** (`src/Core/Application`)
   - Use cases (Create User, Get User, etc.)
   - Command/Query handlers
   - DTOs and mappers

3. **Persistence** (`src/External/Persistence`)
   - Entity Framework Core repositories
   - Database migrations
   - Query specifications

4. **Infrastructure** (`src/External/Infrastructure`)
   - External service integrations
   - Email, SMS, file storage, etc.

5. **Presentation** (`src/External/Presentation`)
   - REST Controllers
   - Request/response models
   - Validation

**Example Endpoints**:
```
POST   /api/users                    # Create user
GET    /api/users/{id}              # Get user by ID
GET    /api/users                   # List all users
PUT    /api/users/{id}              # Update user
DELETE /api/users/{id}              # Delete user
```

### Common Layer (`Backend/Common`)

Shared across all modules:

- **Common.Application**: Cross-cutting concerns, utilities
- **Common.Presentation**: Base controllers, filters, middleware

## ⚙️ Configuration

### Environment Variables

Key configuration via environment variables or `.env` file:

```env
# Database Configuration
DB_CONNECTION_STRING=Host=localhost;Port=15432;Database=trpr;Username=postgres;Password=postgres

# Keycloak
KEYCLOAK_URL=http://localhost:18080
KEYCLOAK_REALM=master
KEYCLOAK_CLIENT_ID=your-client
KEYCLOAK_CLIENT_SECRET=your-secret

# API Settings
API_PORT=8080
API_BASE_URL=http://localhost:5001
LOG_LEVEL=Information
```

### appsettings.json

Located in `Backend/Web/Api/appsettings.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=15432;Database=trpr;Username=postgres;Password=postgres"
  },
  "Keycloak": {
    "Url": "http://localhost:18080",
    "Realm": "master"
  }
}
```

## 💻 Development

### Build Solution
```bash
cd Backend
dotnet build Project.sln
```

### Run Tests
```bash
dotnet test Project.sln
```

### Add New Module

To create a new feature module:

```bash
# 1. Create module directory structure
mkdir -p Modules/YourModule/src/Core/YourModule.Domain
mkdir -p Modules/YourModule/src/Core/YourModule.Application
mkdir -p Modules/YourModule/src/External/YourModule.Persistence
mkdir -p Modules/YourModule/src/External/YourModule.Infrastructure
mkdir -p Modules/YourModule/src/External/YourModule.Presentation

# 2. Create class library projects for each layer
cd Modules/YourModule/src/Core/YourModule.Domain
dotnet new classlib -o .
```

### Hot Reload Development
```bash
cd Backend/Web/Api
dotnet watch run
```

This enables automatic recompilation and restart on code changes.

## 🐳 Docker Deployment

### Build Individual Services

**Backend**:
```bash
docker build -f Backend/Dockerfile -t graduation-backend:latest ./Backend
```

**Gateway**:
```bash
docker build -f Gateway/Dockerfile -t graduation-gateway:latest ./Gateway
```

### Push to Registry

```bash
# Tag image
docker tag graduation-backend:latest myregistry/graduation-backend:latest

# Push to registry
docker push myregistry/graduation-backend:latest
```

### Production Deployment

Modify `docker-compose.yaml` for production:

```yaml
services:
  trpr.backend:
    image: myregistry/graduation-backend:latest  # Use pre-built image
    container_name: trpr.backend
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ASPNETCORE_URLS=http://+:8080
    ports:
      - "5001:8080"
    # Add health checks, restart policy, etc.
```

## 🔐 Security Considerations

- **Authentication**: OAuth 2.0 / OpenID Connect via Keycloak
- **Authorization**: Role-based access control (RBAC)
- **Secrets Management**: Use `.env` for local development, Azure Key Vault for production
- **HTTPS**: Enable in production with valid certificates
- **CORS**: Configure in `Program.cs`

## 📊 Monitoring & Logging

### Logs
- All requests logged via `LogActionFilter`
- Correlation IDs for request tracing
- Check logs in terminal or Docker:
  ```bash
  docker-compose logs -f trpr.backend
  ```

### Health Checks
```bash
curl http://localhost:5001/health
```

## 🤝 Contributing

1. Create a feature branch: `git checkout -b feature/your-feature`
2. Commit changes: `git commit -am 'Add feature'`
3. Push to branch: `git push origin feature/your-feature`
4. Open a Pull Request

## 📝 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 📧 Contact

For questions or support, contact the project maintainers.

---

**Last Updated**: January 2026
