# sample-miniexcel

[![Build & Test](https://github.com/gordon-hung/sample-miniexcel/actions/workflows/build.yml/badge.svg)](https://github.com/gordon-hung/sample-miniexcel/actions/workflows/build.yml) [![Ask DeepWiki](https://img.shields.io/badge/Ask-DeepWiki-blue)](https://deepwiki.com/gordon-hung/sample-miniexcel) [![NuGet](https://img.shields.io/nuget/v/MiniExcel.svg)](https://www.nuget.org/packages/MiniExcel) [![codecov](https://codecov.io/github/gordon-hung/sample-miniexcel/graph/badge.svg)](https://codecov.io/github/gordon-hung/sample-miniexcel) [![Quality gate status](https://sonarcloud.io/api/project_badges/measure?project=gordon-hung_sample-miniexcel&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=gordon-hung_sample-miniexcel) [![OSV-Scanner](https://github.com/gordon-hung/sample-miniexcel/actions/workflows/osv-scanner.yml/badge.svg)](https://github.com/gordon-hung/sample-miniexcel/actions/workflows/osv-scanner.yml)

**English** | [繁體中文](README.zh-TW.md)

A Web API that exports data to Excel with **[MiniExcel](https://github.com/mini-software/MiniExcel)** by filling an `.xlsx` template. It fetches random users from [randomuser.me](https://randomuser.me/) and writes them into `RandomUserTemplates.xlsx`.

## About MiniExcel

MiniExcel is a simple, efficient .NET library for reading and writing Excel (`.xlsx`) and CSV files. It streams rows instead of loading the whole workbook into memory (no Open XML SDK DOM), which keeps memory use low and avoids out-of-memory errors on large files. Main features:

- Query/import Excel as strongly typed objects or `dynamic`, with LINQ and lazy loading
- Create/export Excel from objects, dictionaries, `DataTable` or `IDataReader`
- **Fill data into an Excel template** using `{{property}}` placeholders (used in this sample)
- Column name, index and ignore attributes; CSV support; async APIs

For full usage, see the [official MiniExcel documentation](https://github.com/mini-software/MiniExcel#readme). The previous copy of the upstream README was removed from this repository because it was out of date.

## How the sample works

```
GET /api/RandomUser/Export?results=10
  → RandomUserRequest (MediatR)
  → RandomUserRequestHandler
      ├─ IRandomUserHttpClient → https://randomuser.me/api/?results=10
      └─ stream.SaveAsByTemplate("Resources/RandomUserTemplates.xlsx", data)
  → RandomUser_{unixTime}.xlsx
```

| Project | Responsibility |
|---|---|
| `SampleMiniExcel.Core` | `RandomUserRequestHandler` (template fill), `IRandomUserHttpClient`, `UserInfo`, the `.xlsx` template |
| `SampleMiniExcel.Repositories` | `RandomUserHttpClient` (named `HttpClient` `RandomUserApi`) and randomuser.me response models |
| `SampleMiniExcel.ApiService` | `RandomUserController`, `Program.cs` |
| `test/*` | Core, repository and API tests |

## Endpoints

| Method | Path | Description |
|---|---|---|
| `GET` | `/api/RandomUser?results=n` | Return `n` random users as JSON (streamed `IAsyncEnumerable`) |
| `GET` | `/api/RandomUser/Export?results=n` | Download `n` random users as an `.xlsx` file filled from the template |

## Getting started

Prerequisite: [.NET 11 SDK](https://dotnet.microsoft.com/download). The randomuser.me base URL is set by `RandomUserApi` in `appsettings.Development.json`.

```bash
dotnet build
dotnet test
dotnet run --project src/SampleMiniExcel.ApiService
```

The tests never call randomuser.me: a stub `HttpMessageHandler` answers every request.

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.
