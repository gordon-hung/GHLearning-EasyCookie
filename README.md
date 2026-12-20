# ghlearning-easycookie

[![.NET](https://github.com/gordon-hung/ghlearning-easycookie/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-easycookie/actions/workflows/dotnet.yml) [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/gordon-hung/ghlearning-easycookie) [![codecov](https://codecov.io/gh/gordon-hung/ghlearning-easycookie/graph/badge.svg?token=C8QLMXHVIO)](https://codecov.io/gh/gordon-hung/ghlearning-easycookie)

**English** | [繁體中文](README.zh-TW.md)

## Purpose and scope

GHLearning.EasyCookie is a .NET Web API built to practise modern cloud-native development. It demonstrates **cookie-based authentication with Redis-backed sessions**, distributed tracing, monitoring and a clean, layered architecture.

The system mainly provides account management (login and logout) through cookie authentication, plus a weather-forecast endpoint that shows typical API patterns. All operations are instrumented for monitoring and distributed tracing.

## Tech stack

- .NET 11 / ASP.NET Core Web API
- Cookie authentication with session data stored in Redis (`StackExchange.Redis`)
- MediatR 12
- OpenTelemetry (OTLP, Prometheus) and `prometheus-net`
- Swagger UI
- xUnit, NSubstitute and `Microsoft.AspNetCore.Mvc.Testing`

## Project structure

| Project | Responsibility |
|---|---|
| `GHLearning.EasyCookie.Core` | Entities and repository interfaces (`AccountEntity`, `IAccountRepository`, weather forecasts). |
| `GHLearning.EasyCookie.Application` | MediatR handlers for `Accounts/Login`, `Accounts/Logout` and the weather forecast query; abstractions `IAccountContext` and `ICookieProvider`. |
| `GHLearning.EasyCookie.Infrastructure` | Account repository (configured accounts + Redis), cookie provider, claims helpers, Redis connection factory, correlation IDs. |
| `GHLearning.EasyCookie.SharedKernel` | Shared abstractions such as `ISequentialGuidGenerator`. |
| `GHLearning.EasyCookie.WebApi` | Controllers, correlation and trace middleware, `Program.cs`. |
| `tests/*` | Application, infrastructure and Web API tests. |

## Endpoints

| Method | Path | Description |
|---|---|---|
| `POST` | `/api/Accounts/login` | Sign in with an account from `AccountOptions:Accounts`; issues the authentication cookie. |
| `DELETE` | `/api/Accounts/logout` | Sign out and clear the session. |
| `GET` | `/api/WeatherForecasts` | Sample endpoint. |
| `GET` | `/metrics` | Prometheus metrics. |

Swagger UI is available at `/swagger`.

## Getting started

Prerequisites: [.NET 11 SDK](https://dotnet.microsoft.com/download) and a Redis instance (see `ConnectionStrings:Redis` in `appsettings.json`, default `127.0.0.1:6379`).

```bash
docker run -d --name redis -p 6379:6379 redis
dotnet restore
dotnet build
dotnet test
dotnet run --project src/GHLearning.EasyCookie.WebApi
```

The sample account in `appsettings.json` is for local development only.

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.
