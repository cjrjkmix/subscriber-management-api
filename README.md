# Subscriber API

A simple ASP.NET Core Web API for managing subscribers, built as a learning project.

## Description

Project goal: to develop basic backend development practices.

Built on a layered architecture with clear separation of concerns: HTTP layer, business logic and data models.

## Getting started

**Prerequisites:**
 - [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
 - Git

```bash
git clone https://github.com/cjrjkmix/subscriber-management-api.git
cd subscriber-management-api
dotnet run --project SubscriberApi.Web
```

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
- Serilog (Console + File sinks)
- Swashbuckle (Swagger UI)
- Docker (multi-stage build)

## Project structure

 - **Controllers** — handle HTTP requests and responses.
 - **Services** — contain business logic.
 - **DTOs** — define data contracts for API requests and responses.
 - **Entities** — represent the application data models.

Supporting components:
 - **Exceptions** — custom exception types.
 - **ExceptionHandling** — centralized exception handling.
 - **Middlewares** — custom HTTP request pipeline components.

## License

This project is licensed under the MIT License.