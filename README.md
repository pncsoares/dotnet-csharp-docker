# Docker POC - .NET Applications

A proof of concept project demonstrating containerized .NET applications with a complete Todo API and console application.

## 📁 Project Structure

This repository contains two .NET applications:

- **MyApp** - A console application that demonstrates environment variable usage
- **TodoApi** - A complete RESTful API for managing todos with layered architecture

## 🏗️ TodoApi Architecture

The Todo API follows clean architecture principles with clear separation of concerns:

```text
TodoApi/
├── 📂 DTOs/           # Data Transfer Objects for API layer
├── 📂 Entities/       # Database entities for data layer  
├── 📂 Mappers/        # Object mapping between DTOs and Entities
├── 📂 Repositories/   # Data access layer with repository pattern
├── 📂 Services/       # Business logic layer
├── 📂 Data/           # Entity Framework DbContext
└── 📄 Program.cs      # API configuration and endpoints
```

### 🎯 Features

- **Full CRUD Operations** for todos (Create, Read, Update, Delete)
- **Layered Architecture** (Presentation → Service → Repository → Data)
- **Entity Framework Core** with In-Memory Database
- **Dependency Injection** for loose coupling
- **DTO Mapping** for clean API contracts
- **Swagger/OpenAPI** documentation
- **Input Validation** with data annotations
- **RESTful API Design** with proper HTTP status codes

## 🚀 Prerequisites

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Docker](https://www.docker.com/get-started)
- [Visual Studio Code](https://code.visualstudio.com)

## 🛠️ Getting Started

### Local Development

#### Run the Console App

```bash
# Navigate to console app directory
cd MyApp

# Run the application
dotnet run

# Expected output: "Hello, Human from Console App on [ENVIRONMENT]!"
```

#### Run the Todo API

```bash
# Navigate to API directory
cd TodoApi

# Restore dependencies
dotnet restore

# Run in development mode with hot reload
dotnet watch run

# Or run normally
dotnet run
```

The API will be available at:

- **Base URL**: `http://localhost:5148`
- **Swagger UI**: `http://localhost:5148/swagger/index.html`
- **Health Check**: `http://localhost:5148`

### Using Docker

#### Build and Run with Docker Compose

```bash
# Build and start all services
docker compose --env-file .env.local up --build

# Run in detached mode
docker compose --env-file .env.local up --build -d

# View logs
docker compose logs -f

# Stop services
docker compose --env-file .env.local down
```

#### Individual Docker Commands

```bash
# Build the API image
docker build -f TodoApi/Dockerfile -t todo-api .

# Run the API container
docker run -p 5148:8080 -e ENVIRONMENT_SHORT_NAME=docker todo-api

# Build the console app image
docker build -f MyApp/Dockerfile -t my-app .

# Run the console app container
docker run -e ENVIRONMENT_SHORT_NAME=docker my-app
```

## 📡 API Endpoints

### Todo Management

| Method | Endpoint | Description | Request Body |
|--------|----------|-------------|--------------|
| `GET` | `/api/todos` | Get all todos | - |
| `GET` | `/api/todos/{id}` | Get todo by ID | - |
| `POST` | `/api/todos` | Create new todo | `CreateTodoDto` |
| `PUT` | `/api/todos/{id}` | Update todo | `UpdateTodoDto` |
| `DELETE` | `/api/todos/{id}` | Delete todo | - |

### Data Models

#### TodoDto

```json
{
  "id": "123e4567-e89b-12d3-a456-426614174000",
  "title": "Sample Todo",
  "description": "This is a sample todo item",
  "isCompleted": false,
  "createdAt": "2025-11-13T10:30:00Z",
  "updatedAt": "2025-11-13T10:30:00Z"
}
```

#### CreateTodoDto

```json
{
  "title": "New Todo",
  "description": "Optional description"
}
```

#### UpdateTodoDto

```json
{
  "title": "Updated Todo",
  "description": "Updated description",
  "isCompleted": true
}
```

## 🧪 Testing the API

### Using cURL

```bash
# Create a new todo
curl -X POST http://localhost:5148/api/todos \
  -H "Content-Type: application/json" \
  -d '{"title":"Learn Docker","description":"Complete Docker tutorial"}'

# Get all todos
curl http://localhost:5148/api/todos

# Get todo by ID (replace with actual GUID from create response)
curl http://localhost:5148/api/todos/123e4567-e89b-12d3-a456-426614174000

# Update todo (replace with actual GUID)
curl -X PUT http://localhost:5148/api/todos/123e4567-e89b-12d3-a456-426614174000 \
  -H "Content-Type: application/json" \
  -d '{"title":"Learn Docker","description":"Completed!","isCompleted":true}'

# Delete todo (replace with actual GUID)
curl -X DELETE http://localhost:5148/api/todos/123e4567-e89b-12d3-a456-426614174000
```

### Using Swagger UI

1. Navigate to `http://localhost:5148/swagger/index.html`
2. Explore and test all endpoints interactively
3. View request/response schemas
4. Execute API calls directly from the browser

## 🔧 Development Commands

### Building

```bash
# Build all projects
dotnet build

# Build specific project
dotnet build TodoApi/TodoApi.csproj
dotnet build MyApp/MyApp.csproj
```

### Testing

```bash
# Run tests (if test projects exist)
dotnet test

# Run with coverage
dotnet test --collect:"XPlat Code Coverage"
```

### Database

The TodoApi uses Entity Framework Core with an in-memory database for simplicity. In production, you would:

1. Replace `UseInMemoryDatabase` with a real database provider
2. Add connection string configuration
3. Run migrations: `dotnet ef database update`

## 🐳 Docker Configuration

### Multi-stage Dockerfiles

Both applications use optimized multi-stage Dockerfiles:

- **Build stage**: Compiles the application
- **Runtime stage**: Creates minimal production image
- **Layer caching**: Optimizes build times

### Environment Variables

| Variable | Description | Default |
|----------|-------------|---------|
| `ENVIRONMENT_SHORT_NAME` | Environment identifier | `local` |
| `ASPNETCORE_ENVIRONMENT` | ASP.NET Core environment | `Development` |

## 📚 Architecture Patterns Used

- **Repository Pattern**: Abstracts data access logic
- **Service Layer Pattern**: Encapsulates business logic  
- **Dependency Injection**: Promotes loose coupling
- **DTO Pattern**: Separates API contracts from domain models
- **Mapper Pattern**: Handles object transformations
- **Clean Architecture**: Separates concerns across layers

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch: `git checkout -b feature/amazing-feature`
3. Commit changes: `git commit -m 'Add amazing feature'`
4. Push to branch: `git push origin feature/amazing-feature`
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 🔗 Useful Links

- [.NET Documentation](https://docs.microsoft.com/en-us/dotnet/)
- [Docker Documentation](https://docs.docker.com/)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)
- [ASP.NET Core](https://docs.microsoft.com/en-us/aspnet/core/)
