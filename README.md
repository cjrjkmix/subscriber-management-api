# Subscriber API

A simple ASP.NET Core Web API for managing subscribers, built as learning project.

## Description

Project goal: to develop basic backend development practices.

Built on a multilayer architecture whith division of responsibility between HTTP layer, business logic and data models.

Project is expanding.

## Getting started

**Prerequisites:**
 - [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
 - Git

```bash
git clone https://github.com/your-username/your-repo.git
cd your-repo/SubscriberApi.Web
dotnet run
```

## Tech stack

 - .NET 10 / ASP.NET Core
 - Serilog (Console + File sinks)
 - Swashbuckle (Swagger UI)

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