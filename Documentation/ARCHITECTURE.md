# StreamHub Architecture

## Overview

StreamHub is being developed as a streaming platform with a separate frontend,
backend API, and infrastructure.

```text
User / Browser
      |
      v
Frontend application
      |
      | HTTPS / JSON
      v
ASP.NET Core Web API
      |
      v
Application services
      |
      v
Data and external service integrations
```

## Backend

The backend starts as an ASP.NET Core Web API on .NET 10.

As the application grows, responsibilities should remain clearly separated:

- **API layer:** HTTP endpoints, request/response models, authentication and authorization.
- **Application layer:** application use cases and coordination of operations.
- **Domain layer:** core business rules and concepts.
- **Infrastructure layer:** database access, file storage, and external integrations.

These are logical responsibilities. Separate projects or additional abstractions should
be introduced when the codebase needs them, rather than creating structure without a
practical reason.

## Authentication

Authentication is not configured in the initial scaffold. The application may later
use JWT bearer authentication and OpenID Connect/OAuth 2.0, depending on client and
identity-provider requirements.

OAuth 2.0 is an authorization framework; OpenID Connect adds an identity layer; JWT
is a token format that may be used for tokens. The final approach will be selected
when the authentication requirements are defined.

## Cross-cutting concerns

The application should handle common concerns consistently:

- Structured logging and error handling.
- Request correlation and distributed tracing.
- Input validation and consistent API error responses.
- Authentication and authorization.
- Automated unit and integration testing.
- Health checks and application monitoring.

These are architectural goals, not claims that every capability is already implemented.

## Design principles

- Keep responsibilities focused and boundaries clear.
- Prefer simple solutions over unnecessary abstractions.
- Use dependency injection for services and infrastructure dependencies.
- Keep secrets out of source control.
- Use asynchronous I/O and cancellation where appropriate.
- Test business rules and important API workflows.
- Update this document when meaningful architectural decisions are made.
