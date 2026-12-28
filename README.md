# Survey Basket API

Survey Basket is a RESTful survey and polling API built with ASP.NET Core 9. It supports JWT authentication, poll and question management, answer collection, voting, refresh-token rotation, and survey result reporting.

## Latest Updates

The repository has the following recent updates:

- **27 December 2026:** Added IP-based authentication rate limiting, per-user current-poll rate limiting, and voting concurrency limiting. Requests that exceed a limit return HTTP `429 Too Many Requests`.
- **27 December 2026:** Added `/health` checks for SQL Server, Hangfire, and SMTP, with a health-check UI response.
- **27 December 2026:** Added question search, sorting, and pagination through `PageNumber`, `PageSize`, `SearchValue`, `SortColumn`, and `SortDirection`.
- **26 December 2026:** Added user management, disabled-user support, role assignment, status toggling, and account unlocking.
- **21 December 2026:** Added role CRUD, soft role status toggling, permission claims, and permission-based endpoint authorization.
- **20 December 2026:** Added role-based and permission-based JWT authorization. Confirmed self-registration users receive the default `Member` role.
- **20 December 2026:** Added account profile updates, password changes, forgotten-password requests, reset-password handling, and password-reset email delivery.
- **19 December 2026:** Added Hangfire notification jobs and a secured `/jobs` dashboard.

## Features

- ASP.NET Core Identity authentication
- User registration with email confirmation and confirmation-email resend
- JWT access tokens and refresh tokens
- Refresh-token rotation and revocation
- Forgot-password and reset-password flows
- Authenticated profile and password management
- Role and permission-based authorization
- User and role administration
- Disabled-user and locked-user handling
- Poll creation, publication, updating, and deletion
- Poll questions with multiple answers
- Question search, sorting, and pagination
- Available-current-poll queries
- User voting with one answer per question
- Vote row data and result aggregation by day and question
- Endpoint rate limiting
- SQL Server, Hangfire, and SMTP health checks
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

Most management endpoints require a valid JWT bearer token. Authorization is enforced by either the user's role or a named permission claim embedded in the token.

### Roles and permissions

The database seeds two roles:

| Role | Purpose |
|---|---|
| `Admin` | Management role. It receives every seeded permission and can manage polls, questions, users, roles, and results. |
| `Member` | Default role assigned to every confirmed user who registers through `/Auth/register`. Members can view published current polls, vote, and manage their own account. |

The seeded admin account is:

```text
Email: admin@survey-basket.com
Password: P@ssword147
```

This is a development seed credential. Change it immediately in a deployed or shared environment by signing in and changing the password or creating a new administrator and disabling/removing the seed account.

The available permission names are:

| Permission | Allows |
|---|---|
| `polls:read` | List and retrieve polls |
| `polls:add` | Create polls |
| `polls:update` | Update polls and publish/unpublish them |
| `polls:delete` | Delete polls |
| `questions:read` | List and retrieve questions |
| `questions:add` | Create questions |
| `questions:update` | Update questions and change their status |
| `users:read` | List and retrieve users |
| `users:add` | Create users |
| `users:update` | Update users, assign roles, change status, and unlock accounts |
| `roles:read` | List and retrieve roles |
| `roles:add` | Create roles |
| `roles:update` | Update roles and change role status |
| `results:read` | Read poll result reports |

Custom roles can be given any of these permission names. JWT access and refresh tokens contain the user's current role and permission claims, so users must log in again after their role or permissions change.

## Using the application

### Public user flow

1. Call `POST /Auth/register` with an email, password, first name, and last name.
2. Open the confirmation email and call `POST /Auth/confirm-email` with the `userId` and confirmation `code`.
3. Call `POST /Auth` to obtain an access token and refresh token.
4. Send the access token as `Authorization: Bearer <access-token>` for protected endpoints.
5. Call `GET /api/polls/current` to see published polls that are currently available.
6. Call `GET /api/polls/{pollId}/vote` to start a vote and receive the active questions and answers.
7. Call `POST /api/polls/{pollId}/vote` once with the selected question and answer IDs.
8. Use `GET /me` to view the current profile and `PUT /me/info` or `PUT /me/change-password` to manage the account.

Self-registered users cannot use poll-management, question-management, user-management, role-management, or result endpoints unless an administrator assigns additional roles and permissions.

### Administrator flow

1. Sign in with the seeded admin account or an account assigned the `Admin` role or equivalent permissions.
2. Create or update a poll with `POST /api/polls` or `PUT /api/polls/{id}`.
3. Add questions and answers with `POST /api/polls/{pollId}/questions`.
4. Review or filter questions with `GET /api/polls/{pollId}/questions?pageNumber=1&pageSize=10&searchValue=...&sortColumn=Content&sortDirection=ASC`.
5. Publish or unpublish the poll with `PUT /api/polls/{id}/togglePublish`.
6. Monitor row-level votes and aggregate reports through the three `/api/polls/{pollId}/results/*` endpoints.
7. Create users and assign roles with `POST /api/users`; update their roles with `PUT /api/users/{id}`.
8. Disable or enable a user with `PUT /api/users/{id}/toggle-status`, or unlock a locked account with `PUT /api/users/{id}/unlock`.
9. Create custom roles with `POST /api/roles` and assign permission names to them.

### Role-specific endpoint access

| Role / access | Typical actions |
|---|---|
| Anonymous | Register, confirm or resend email confirmation, log in, refresh or revoke tokens, request a password reset, and reset a password |
| `Member` | Use `/me`, list current polls, start voting, submit a vote, and manage their own profile/password |
| `Admin` or a role with matching permissions | Read/manage polls and questions, read results, manage users and roles according to the permissions assigned to that role |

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
| `POST` | `/Auth/forget-password` | Send a password-reset code by email |
| `POST` | `/Auth/reset-password` | Reset a password using the email and reset code |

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

Example forgot-password request:

```json
{
  "email": "user@example.com"
}
```

Example reset-password request:

```json
{
  "email": "user@example.com",
  "code": "reset-code-from-email",
  "newPassword": "YourNewPassword123!"
}
```

### Account

Base route: `/me`

All account endpoints require authentication:

| Method | Route | Description |
|---|---|---|
| `GET` | `/me` | Get the authenticated user's profile |
| `PUT` | `/me/info` | Update first and last name |
| `PUT` | `/me/change-password` | Change the authenticated user's password |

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

Question-list requests support `pageNumber`, `pageSize`, `searchValue`, `sortColumn`, and `sortDirection` query parameters. The default page is 1 with 10 items and ascending sorting.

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

### User administration

Base route: `/api/users`

| Method | Route | Permission | Description |
|---|---|---|---|
| `GET` | `/api/users` | `users:read` | List users and their roles |
| `GET` | `/api/users/{id}` | `users:read` | Get a user |
| `POST` | `/api/users` | `users:add` | Create a user and assign existing roles |
| `PUT` | `/api/users/{id}` | `users:update` | Update profile details and assigned roles |
| `PUT` | `/api/users/{id}/toggle-status` | `users:update` | Disable or enable a user |
| `PUT` | `/api/users/{id}/unlock` | `users:update` | Unlock a temporarily locked account |

Example create-user request:

```json
{
  "firstName": "Jane",
  "lastName": "Doe",
  "email": "jane@example.com",
  "password": "YourPassword123!",
  "roles": [
    "Member"
  ]
}
```

### Role administration

Base route: `/api/roles`

| Method | Route | Permission | Description |
|---|---|---|---|
| `GET` | `/api/roles?includeDisabled=false` | `roles:read` | List roles; optionally include disabled roles |
| `GET` | `/api/roles/{id}` | `roles:read` | Get a role and its permissions |
| `POST` | `/api/roles` | `roles:add` | Create a role with permission claims |
| `PUT` | `/api/roles/{id}` | `roles:update` | Replace the role name and permissions |
| `PUT` | `/api/roles/{id}/toggle-status` | `roles:update` | Disable or enable a role |

Example role request:

```json
{
  "name": "SurveyManager",
  "permissions": [
    "polls:read",
    "polls:add",
    "polls:update",
    "questions:read",
    "questions:add",
    "questions:update",
    "results:read"
  ]
}
```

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

### Health and rate limiting

In all environments, `GET /health` reports the health of SQL Server, the Hangfire server, and the SMTP provider using a health-check UI JSON response.

The configured rate limits are:

| Policy | Scope | Limit |
|---|---|---|
| IP limit | All `/Auth` endpoints | 2 requests per IP every 20 seconds |
| User limit | `GET /api/polls/current` | 2 requests per authenticated user every 20 seconds |
| Concurrency limit | All `/api/polls/{pollId}/vote` endpoints | 1000 concurrent permits and 100 queued requests |

When a limit is exceeded, the API responds with HTTP `429 Too Many Requests`.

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
