# Survey Basket API

Survey Basket is a RESTful survey and polling API built with ASP.NET Core 9. It supports JWT authentication, poll and question management, answer collection, voting, refresh-token rotation, and survey result reporting.

## Features

- ASP.NET Core Identity authentication
- User registration with email confirmation and confirmation-email resend
- JWT access tokens and refresh tokens
- Refresh-token rotation and revocation
- Poll creation, publication, updating, and deletion
- Poll questions with multiple answers
- Available-current-poll queries
- User voting with one answer per question
- Vote row data and result aggregation by day and question
- EF Core SQL Server persistence and migrations
- FluentValidation request validation
- Mapster DTO mapping
- Hybrid caching
- Serilog structured and console/file logging
- SMTP email delivery for account confirmation and poll notifications
- Hangfire background jobs for confirmation emails and poll notifications
- OpenAPI and Swagger UI in the Development environment
- Result-based error handling and RFC-style problem responses

## Technology Stack

| Area | Technology |
|---|---|
| Framework | ASP.NET Core 9 / C# |
| Authentication | ASP.NET Core Identity, JWT Bearer |
| Data | Entity Framework Core 9, SQL Server |
| Validation | FluentValidation |
| Mapping | Mapster |
| API Documentation | OpenAPI, Swagger UI |
| Logging | Serilog |
| Caching | Microsoft.Extensions.Caching.Hybrid |

## API Overview

All `/api/polls/**` endpoints require a valid JWT bearer token.

### Authentication

Base route: `/Auth`

| Method | Route | Description |
|---|---|---|
| `POST` | `/Auth` | Authenticate with email and password |
| `POST` | `/Auth/refresh` | Rotate a refresh token and return a new token pair |
| `POST` | `/Auth/revoke-refresh-token` | Revoke an active refresh token |
| `POST` | `/Auth/register` | Register a user and send an email confirmation link |
| `POST` | `/Auth/confirm-email` | Confirm a user's email address |
| `POST` | `/Auth/resend-confirmation-email` | Resend the confirmation email |

Email confirmation is required before a user can log in. Send a protected endpoint an access token:

```http
Authorization: Bearer <access-token>
```

Example login request:

```json
{
  "email": "user@example.com",
  "password": "YourPassword123!"
}
```

Example registration request:

```json
{
  "email": "user@example.com",
  "password": "YourPassword123!",
  "firstName": "Jane",
  "lastName": "Doe"
}
```

Example email confirmation request:

```json
{
  "userId": "user-id-from-confirmation-email",
  "code": "confirmation-code-from-email"
}
```

Example resend request:

```json
{
  "email": "user@example.com"
}
```

### Polls

Base route: `/api/polls`

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/polls` | Get all polls |
| `GET` | `/api/polls/current` | Get currently available published polls |
| `GET` | `/api/polls/{id}` | Get a poll by ID |
| `POST` | `/api/polls` | Create a poll |
| `PUT` | `/api/polls/{id}` | Update a poll |
| `DELETE` | `/api/polls/{id}` | Delete a poll |
| `PUT` | `/api/polls/{id}/togglePublish` | Publish or unpublish a poll |

Example poll request:

```json
{
  "title": "Developer Conference Survey",
  "summary": "Help us improve the next conference.",
  "startsAt": "2026-12-15",
  "endsAt": "2026-12-31"
}
```

### Questions

Base route: `/api/polls/{pollId}/questions`

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/polls/{pollId}/questions` | Get all questions for a poll |
| `GET` | `/api/polls/{pollId}/questions/{id}` | Get a question |
| `POST` | `/api/polls/{pollId}/questions` | Add a question and its answers |
| `PUT` | `/api/polls/{pollId}/questions/{id}` | Update a question and its answers |
| `PUT` | `/api/polls/{pollId}/questions/{id}/toggleStatus` | Activate or deactivate a question |

Example question request:

```json
{
  "content": "Which track are you interested in?",
  "answers": [
    "Cloud",
    "Security",
    "Data"
  ]
}
```

### Voting

Base route: `/api/polls/{pollId}/vote`

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/polls/{pollId}/vote` | Start voting and retrieve available questions |
| `POST` | `/api/polls/{pollId}/vote` | Submit answers for the poll |

Example vote request:

```json
{
  "answers": [
    {
      "questionId": 1,
      "answerId": 3
    },
    {
      "questionId": 2,
      "answerId": 5
    }
  ]
}
```

### Results

Base route: `/api/polls/{pollId}/results`

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/polls/{pollId}/results/row-data` | Get poll votes with voter and selected-answer details |
| `GET` | `/api/polls/{pollId}/results/votes-per-day` | Get vote counts grouped by submission date |
| `GET` | `/api/polls/{pollId}/results/votes-per-question` | Get answer counts grouped by question |

## Domain Model

- `ApplicationUser` extends ASP.NET Core Identity.
- `Poll` contains title, summary, publication state, start date, end date, and audit fields.
- `Question` belongs to a poll and can be active or inactive.
- `Answer` belongs to a question.
- `Vote` associates a poll with a user and submission time.
- `VoteAnswer` connects a vote to a question and selected answer.
- `RefreshToken` stores refresh-token and expiration state.
- `AuditableEntity` tracks creator and modifier information.

## Project Structure

```text
Survey-Basket/
├── Survey-Basket.sln
└── Survey-Basket.API/
    ├── Abstractions/          # Result and error primitives
    ├── Authentication/        # JWT provider and options
    ├── Contracts/             # Request and response models
    ├── Controllers/           # HTTP endpoints
    ├── Entities/              # Domain and Identity entities
    ├── Errors/                # Domain errors and exception handler
    ├── Extensions/            # User-related helpers
    ├── Helpers/               # Email template rendering
    ├── Mapping/               # Mapster configuration
    ├── Persistence/           # DbContext and EF Core migrations
    ├── Services/              # Application services
    ├── Settings/              # Mail settings
    ├── Templates/             # Email templates
    ├── Properties/
    │   └── launchSettings.json
    ├── DependencyInjection.cs
    ├── Program.cs
    └── appsettings*.json
```

## Requirements

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- SQL Server or SQL Server LocalDB
- Entity Framework Core CLI

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/mans0147/Survey-Basket.git
cd Survey-Basket
```

### 2. Configure SQL Server

The default development connection uses SQL Server LocalDB:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=SurveyBasket;Trusted_Connection=true;Encrypt=false;"
  }
}
```

For another SQL Server instance, update `Survey-Basket.API/appsettings.json` or set:

```bash
ConnectionStrings__DefaultConnection="<your-sql-server-connection-string>"
```

### 3. Configure JWT settings

Store the JWT key with user secrets and keep it private:

```bash
cd Survey-Basket.API
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "replace-with-a-long-random-secret"
dotnet user-secrets set "Jwt:Issuer" "SurveyBasketApp"
dotnet user-secrets set "Jwt:Audience" "SurveyBasketApp Users"
dotnet user-secrets set "Jwt:ExpirationInMinutes" "30"
```

You can also configure these values through environment variables:

```bash
Jwt__Key="<your-secret>"
Jwt__Issuer="SurveyBasketApp"
Jwt__Audience="SurveyBasketApp Users"
Jwt__ExpirationInMinutes="30"
```

### 4. Restore dependencies and apply migrations

```bash
dotnet restore Survey-Basket.sln
dotnet tool install --global dotnet-ef
dotnet ef database update --project Survey-Basket.API
```

### 5. Run the API

```bash
dotnet run --project Survey-Basket.API
```

In Development mode, the launch profiles provide Swagger UI at:

- HTTP: `http://localhost:5150/swagger/index.html`
- HTTPS: `https://localhost:7060/swagger/index.html`
- OpenAPI: `/openapi/v1.json`

## Configuration

| Key | Purpose |
|---|---|
| `ConnectionStrings:DefaultConnection` | SQL Server database connection |
| `Jwt:Key` | Symmetric key used to sign JWT access tokens |
| `Jwt:Issuer` | Expected JWT issuer |
| `Jwt:Audience` | Expected JWT audience |
| `Jwt:ExpirationInMinutes` | Access-token lifetime in minutes |
| `AllowedOrigins` | Origins permitted by the CORS policy |
| `MailSettings:Mail` | SMTP sender email address |
| `MailSettings:Password` | SMTP account password |
| `MailSettings:Host` | SMTP server hostname |
| `MailSettings:Port` | SMTP server port (STARTTLS is used) |
| `ConnectionStrings:HangfireConnection` | SQL Server connection used to persist background jobs |
| `HangfireSettings:Username` | Username for the Hangfire dashboard |
| `HangfireSettings:Password` | Password for the Hangfire dashboard |
| `Serilog` | Logging levels and outputs |

Nested settings can be overridden with environment variables using double underscores, for example `Jwt__Key` and `ConnectionStrings__DefaultConnection`.

Configure valid SMTP credentials and a Hangfire SQL Server connection before running the API. Keep passwords and other secrets in user secrets or environment variables rather than committing them to configuration files. For example:

```bash
MailSettings__Mail="your-sender@example.com"
MailSettings__Password="<your-smtp-password>"
MailSettings__Host="smtp.example.com"
MailSettings__Port="587"
ConnectionStrings__HangfireConnection="<your-hangfire-sql-server-connection-string>"
HangfireSettings__Username="<dashboard-username>"
HangfireSettings__Password="<dashboard-password>"
```

The Hangfire dashboard is available at `/jobs` and is protected with the configured dashboard credentials. Poll notification emails are queued when a poll is published with a start date of today; a daily background job also notifies users about polls starting that day.

## Persistence

`ApplicationDbContext` combines EF Core with ASP.NET Core Identity and manages:

- Polls
- Questions
- Answers
- Votes
- Vote answers
- Identity users
- Refresh tokens

Migrations are stored in `Survey-Basket.API/Persistence/Migrations`.

## License

No license has been specified for this repository.
