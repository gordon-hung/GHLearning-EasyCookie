# ghlearning-cookie-sample

[![.NET](https://github.com/gordon-hung/ghlearning-cookie-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-cookie-sample/actions/workflows/dotnet.yml) [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/gordon-hung/ghlearning-cookie-sample) [![codecov](https://codecov.io/gh/gordon-hung/ghlearning-cookie-sample/graph/badge.svg?token=C8QLMXHVIO)](https://codecov.io/gh/gordon-hung/ghlearning-cookie-sample)

[English](README.md) | **繁體中文**

## 目的和範圍

GHLearning.CookieSample 是一個 .NET Web API 專案，用來學習現代雲端原生開發實務。它示範了 **以 Cookie 為基礎、搭配 Redis 會話儲存的身分驗證**、分散式追蹤、監控與簡潔的分層架構。

本系統主要透過 Cookie 驗證提供帳戶管理（登入與登出），並以天氣預報端點展示典型的 API 模式。所有操作都具備監控與分散式追蹤。

## 技術堆疊

- .NET 11 / ASP.NET Core Web API
- Cookie 驗證，會話資料存放於 Redis（`StackExchange.Redis`）
- MediatR 12
- OpenTelemetry（OTLP、Prometheus）與 `prometheus-net`
- Swagger UI
- xUnit、NSubstitute 與 `Microsoft.AspNetCore.Mvc.Testing`

## 專案結構

| 專案 | 職責 |
|---|---|
| `GHLearning.CookieSample.Core` | 實體與 Repository 介面（`AccountEntity`、`IAccountRepository`、天氣預報）。 |
| `GHLearning.CookieSample.Application` | `Accounts/Login`、`Accounts/Logout` 與天氣預報查詢的 MediatR 處理器；抽象介面 `IAccountContext`、`ICookieProvider`。 |
| `GHLearning.CookieSample.Infrastructure` | 帳戶 Repository（設定檔帳戶 + Redis）、Cookie provider、Claims 輔助方法、Redis 連線 factory、Correlation ID。 |
| `GHLearning.CookieSample.SharedKernel` | 共用抽象，例如 `ISequentialGuidGenerator`。 |
| `GHLearning.CookieSample.WebApi` | Controller、Correlation 與 Trace 中介軟體、`Program.cs`。 |
| `tests/*` | 應用層、基礎設施層與 Web API 測試。 |

## 端點

| 方法 | 路徑 | 說明 |
|---|---|---|
| `POST` | `/api/Accounts/login` | 以 `AccountOptions:Accounts` 中的帳戶登入，並發出驗證 Cookie。 |
| `DELETE` | `/api/Accounts/logout` | 登出並清除會話。 |
| `GET` | `/api/WeatherForecasts` | 範例端點。 |
| `GET` | `/metrics` | Prometheus 指標。 |

Swagger UI 位於 `/swagger`。

## 快速開始

需求：[.NET 11 SDK](https://dotnet.microsoft.com/download) 與 Redis（連線字串見 `appsettings.json` 的 `ConnectionStrings:Redis`，預設 `127.0.0.1:6379`）。

```bash
docker run -d --name redis -p 6379:6379 redis
dotnet restore
dotnet build
dotnet test
dotnet run --project src/GHLearning.CookieSample.WebApi
```

`appsettings.json` 中的範例帳戶僅供本機開發使用。

## 給 AI agent

儲存庫慣例與指令請見 [AGENTS.md](AGENTS.md)。
