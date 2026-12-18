# Subscriber API

A simple ASP.NET Core Web API for managing subscribers, built as a learning project.

## Description

Project goal: to develop basic backend development practices.

Built on a layered architecture with clear separation of concerns: HTTP layer, business logic and data models.

> **Status**: the CRUD endpoints currently use in-memory store. The EFCore +
> PostgreSQL persistence layer is wired and being built; the API checks the
> database connection at startup.

## Getting started

**Prerequisites:**
 - [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
 - Git

```bash
git clone https://github.com/cjrjkmix/subscriber-management-api.git
cd subscriber-management-api
dotnet run --project SubscriberApi.Web
```

Without a configured database the app still runs, but the startup connection
check logs a failture. To set up the database, see
[Local database](#local-database-development).

## Local database (development)

1. Start PostgreSQL:
   
   ```bash
   docker run -d --name subapi-dev \
   -e POSTGRES_PASSWORD=***** \
   -e POSTGRES_DB=***** \
   -p ****:5432 \
   -v subapi-data:/var/lib/postgresql \
   postgres:18
   ```

2. Set the connection string via user-secrets (run from "SubscriberApi.Web"):

   ```bash
   docker user-secrets init
   docker user-secrets set \
   "ConnectionStrings:SubApiDbConnection" "Host=localhost;Port=5435;Database=*****;Username=postgres;Password=*****"
   ```

User secrets are stored in your user profile, outside the repository, and are
never commited. Port, database name and password must match between the
container and the connection string.

## Running with Docker

**Prerequisites:**
 - [Docker Desktop](https://www.docker.com/products/docker-desktop/) (or Docker Engine on Linux)

### Build the image

```bash
docker build -t subscriber-api:dev .
```

### Run the container

```bash
docker run -d --name sub-api -p 5000:8080 subscriber-api:dev
```

### Verify

- Swagger UI: http://localhost:5000/swagger
- Logs: `docker logs sub-api`
- Stop: `docker stop sub-api`
- Remove: `docker rm sub-api`

> The image is tagged `:dev` and runs with `ASPNETCORE_ENVIRONMENT=Development` to enable Swagger UI and verbose logging.
> It uses HTTP only (port `8080` inside the container, mapped to `5000` on the host).
> HTTPS termination is not configured for the container.

## Tech stack

- .NET 10 / ASP.NET Core
- EF Core + PostgreSQL (Npgsql)
- Serilog (Console + File sinks)
- Swashbuckle (Swagger UI)
- Docker (multi-stage build)

## Project structure

- **SubscriberApi.Web**:
	- Composition root (`Program.cs`)
	- **Controllers** — handle HTTP requests and responses.
	- **ExceptionHandling** — centralized exception handling.
	- **Middlewares** — custom HTTP request pipeline components.

- **SubscriberApi.Core**:
	- **Services** — contain business logic.
	- **DTOs** — define data contracts for API requests and responses.
	- **Entities** — represent the application data models.
	- **Exceptions** — custom exception types.

- **SubscriberApi.Data**:
	- EF Core persistence: `DbContext` and provider registration


## License

This project is licensed under the MIT License.