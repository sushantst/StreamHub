# StreamHub

StreamHub is a streaming platform project.

## Repository structure

- `backend/` — ASP.NET Core Web API and backend services.
- `frontend/` — frontend application.
- `infrastructure/` — deployment and infrastructure resources.
- `Documentation/` — project documentation.
- `Build configuration/` — notes about repository build configuration.

## Backend

The initial backend is an ASP.NET Core Web API targeting .NET 10.

## Getting started

Install the .NET 10 SDK.

From the repository root, restore and build the API:

```bash
dotnet restore backend/StreamHubBackend/StreamHub.Api/StreamHub.Api.csproj
dotnet build backend/StreamHubBackend/StreamHub.Api/StreamHub.Api.csproj
```

Run the API:

```bash
dotnet run --project backend/StreamHubBackend/StreamHub.Api/StreamHub.Api.csproj
```

See [ARCHITECTURE.md](ARCHITECTURE.md) for the current architectural direction.
