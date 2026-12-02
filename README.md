# Survey Basket REST API

Survey Basket is a RESTful API built with ASP.NET Core for managing polls. The project is under active development and currently provides endpoints to create, retrieve, update, and delete polls.

> **Current status:** Polls are stored in memory. All data is lost when the application stops or restarts.

## Features

- REST API endpoints for poll CRUD operations
- ASP.NET Core controller-based API
- Separate request and response contracts
- Mapster-based object mapping
- FluentValidation request validation
- Dependency injection for application services
- OpenAPI documentation and Swagger UI in Development
- HTTP-to-HTTPS redirection

## Technology Stack

- C# and .NET 9
- ASP.NET Core Web API
- Mapster
- FluentValidation
- OpenAPI and Swagger UI

## Project Structure

```text
Survey-Basket/
├── Survey-Basket.sln
└── Survey-Basket.API/
    ├── Contracts/
    │   ├── Requests/
    │   │   └── CreatePollRequest.cs
    │   ├── Responses/
    │   │   └── PollResponse.cs
    │   └── Validations/
    │       └── CreatePollRequestValidator.cs
    ├── Controllers/
    │   └── PollsController.cs
    ├── Mapping/
    ├── Models/
    │   └── Poll.cs
    ├── Services/
    │   ├── IPollService.cs
    │   └── PollService.cs
    ├── DependencyInjection.cs
    ├── Program.cs
    └── Survey-Basket.API.csproj
```

## Poll Data

A poll currently has these fields:

| Field | Type | Description |
|---|---|---|
| `Id` | Integer | Poll identifier |
| `Title` | String | Poll title |
| `Description` | String | Poll description |

## API Endpoints

The API base route is `/api/polls`.

| Method | Route | Description | Successful response |
|---|---|---|---|
| `GET` | `/api/polls` | Get all polls | `200 OK` |
| `GET` | `/api/polls/{id}` | Get a poll by ID | `200 OK`; `404 Not Found` if missing |
| `POST` | `/api/polls` | Create a poll | `201 Created` |
| `PUT` | `/api/polls/{id}` | Update a poll | `204 No Content`; `404 Not Found` if missing |
| `DELETE` | `/api/polls/{id}` | Delete a poll | `204 No Content`; `404 Not Found` if missing |

### Create or update a poll

Send a JSON request body with a title and description:

```json
{
  "title": "Favorite programming language",
  "description": "Choose the programming language you use most."
}
```

Validation rules for the request:

- `Title` is required and must be 3–100 characters.
- `Description` is required and must be 3–1000 characters.

## Getting Started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)

### Run locally

```bash
git clone https://github.com/mans0147/Survey-Basket.git
cd Survey-Basket
dotnet restore
dotnet run --project Survey-Basket.API
```

The configured launch profiles use:

- HTTP: `http://localhost:5150`
- HTTPS: `https://localhost:7060`

When running in the Development environment, Swagger UI is available at:

- `http://localhost:5150/swagger/index.html`
- `https://localhost:7060/swagger/index.html`

## Current Limitations and Future Work

- Polls are held in a static in-memory list; there is no database persistence.
- The current API manages polls only; survey questions, answer options, and voting are not implemented yet.
- Authentication and authorization are not currently configured.
- Tests and production deployment configuration have not yet been added.

Potential next steps include database persistence, survey and voting features, authentication, and automated tests.

## License

No license has been specified for this repository yet.
