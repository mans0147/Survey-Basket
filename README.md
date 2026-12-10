# Survey Basket REST API

Survey Basket is a RESTful ASP.NET Core 9 API for creating and managing polls, organizing questions and answers, and collecting survey responses. It uses ASP.NET Core Identity, JWT bearer authentication, refresh-token rotation, Entity Framework Core, and SQL Server.

## Features

- Login with ASP.NET Core Identity
- JWT access tokens and refresh tokens
- Refresh-token rotation and revocation
- Poll creation, updating, deletion, and publish-state toggling
- Question and answer management
- Protected poll and question endpoints
- Result-based error handling and automatic validation
- EF Core persistence with SQL Server and migrations
- Mapster request/response mapping
- FluentValidation request validation
- Swagger/OpenAPI documentation in Development

## Technology Stack

- C# and .NET 9
- ASP.NET Core Web API
- ASP.NET Core Identity
- JWT Bearer authentication
- Entity Framework Core 9
- SQL Server / SQL Server LocalDB
- Mapster
- FluentValidation
- Swashbuckle / Swagger UI

## API Areas

### Authentication

| Method | Route | Description |
|---|---|---|
| `POST` | `/Auth` | Log in and receive access and refresh tokens |
| `POST` | `/Auth/refresh` | Rotate the refresh token and issue a new token pair |
| `POST` | `/Auth/revoke-refresh-token` | Revoke an active refresh token |

Send an access token to protected endpoints using a bearer header:

```http
Authorization: Bearer <access-token>
```

### Polls

| Method | Route | Description | Success |
|---|---|---|---|
| `GET` | `/api/polls` | Get all polls | `200 OK` |
| `GET` | `/api/polls/{id}` | Get a poll by ID | `200 OK` / `404 Not Found` |
| `POST` | `/api/polls` | Create a poll | `201 Created` |
| `PUT` | `/api/polls/{id}` | Update a poll | `204 No Content` |
| `DELETE` | `/api/polls/{id}` | Delete a poll | `204 No Content` |
| `PUT` | `/api/polls/{id}/togglePublish` | Toggle published status | `204 No Content` |

All poll endpoints require a valid JWT bearer token.

### Questions

| Method | Route | Description | Success |
|---|---|---|---|
| `GET` | `/api/polls/{pollId}/questions` | Get all questions for a poll | `200 OK` |
| `GET` | `/api/polls/{pollId}/questions/{id}` | Get a question by ID | `200 OK` / `404 Not Found` |
| `POST` | `/api/polls/{pollId}/questions` | Add a question to a poll | `201 Created` |
| `PUT` | `/api/polls/{pollId}/questions/{id}` | Update a question | `204 No Content` |
| `PUT` | `/api/polls/{pollId}/questions/{id}/toggleStatus` | Toggle a question's status | `204 No Content` |
| `DELETE` | `/api/polls/{pollId}/questions/{id}` | Delete a question | `204 No Content` |

All question endpoints require a valid JWT bearer token.

## Project Structure

```text
Survey-Basket/
├── Survey-Basket.sln
└── Survey-Basket.API/
    ├── Abstractions/          # Shared Result and Error types
    ├── Authentication/        # JWT options and token provider
    ├── Contracts/             # Request and response DTOs
    ├── Controllers/           # Auth, polls, and questions endpoints
    ├── Entities/              # Identity user and domain entities
    ├── Errors/                # Application error definitions
    ├── Mapping/               # Mapster mappings
    ├── Persistence/           # EF Core context and migrations
    ├── Services/              # Auth, poll, and question business logic
    ├── DependencyInjection.cs # Application service registration
    ├── Program.cs             # Application entry point
    └── appsettings.json       # Database, JWT, CORS, and logging settings
```

## Domain Model

- `ApplicationUser` extends ASP.NET Core Identity
- `Poll` contains the survey title, summary, publication state, and schedule
- `Question` belongs to a poll
- `Answer` belongs to a question
- `RefreshToken` stores user refresh-token state
- `AuditableEntity` provides created/modified audit fields

## Requirements

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- SQL Server or SQL Server LocalDB
- EF Core CLI for database migrations

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/mans0147/Survey-Basket.git
cd Survey-Basket
```

### 2. Configure SQL Server

Update `Survey-Basket.API/appsettings.json` or provide the `ConnectionStrings__DefaultConnection` environment variable:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=SurveyBasket;Trusted_Connection=true;Encrypt=false"
  }
}
```

The development settings can be changed in `Survey-Basket.API/appsettings.Development.json`.

### 3. Configure JWT settings

Set the JWT configuration through user secrets or environment variables. The following values are read from the `Jwt` configuration section:

```bash
cd Survey-Basket.API

dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "replace-with-a-long-random-secret"
dotnet user-secrets set "Jwt:Issuer" "SurveyBasketApp"
dotnet user-secrets set "Jwt:Audience" "SurveyBasketApp Users"
dotnet user-secrets set "Jwt:ExpirationInMinutes" "30"
```

The JWT key must remain private and should be replaced in every deployed environment.

### 4. Restore dependencies and apply migrations

```bash
dotnet restore
dotnet tool install --global dotnet-ef
dotnet ef database update --project Survey-Basket.API
```

### 5. Run the API

```bash
dotnet run --project Survey-Basket.API
```

When running in the Development environment, open:

- Swagger UI: `https://localhost:7060/swagger/index.html`
- Swagger UI: `http://localhost:5150/swagger/index.html`
- OpenAPI document: `/openapi/v1.json`

The launch profile URLs are defined in `Survey-Basket.API/Properties/launchSettings.json`.

## Configuration

| Key | Purpose |
|---|---|
| `ConnectionStrings:DefaultConnection` | SQL Server database connection |
| `Jwt:Key` | Symmetric key used to sign JWT access tokens |
| `Jwt:Issuer` | Expected JWT issuer |
| `Jwt:Audience` | Expected JWT audience |
| `Jwt:ExpirationInMinutes` | Access-token lifetime |
| `AllowedOrigins` | Origins permitted by the CORS policy |

Environment variables can override JSON settings using double underscores, for example `Jwt__Key` and `ConnectionStrings__DefaultConnection`.

## Persistence

`ApplicationDbContext` combines EF Core with ASP.NET Core Identity and manages polls, questions, answers, and refresh tokens. EF Core migrations are stored in `Survey-Basket.API/Persistence/Migrations`.

## License

No license has been specified for this repository.
