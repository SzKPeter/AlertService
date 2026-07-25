# Tech Stack and Architecture Baseline

This document consolidates the decisions in the preceding documents into the technical baseline for the PoC. The product is a topic-based alerting platform: administrators manage topics and source channels, users subscribe to topics, events enter through a normalized ingestion boundary, and asynchronous services match and deliver notifications.

## Architecture approach

Build a **modular monolith with microservice-ready boundaries**. The PoC is one deployable application and one database, which keeps implementation and local development simple. Its modules communicate through explicit application contracts rather than direct implementation coupling:

- Identity and access
- Admin operations: topics, event-source channels, and notification-channel configuration
- User alert subscriptions and delivery preferences
- Event-source integration and normalized ingestion
- Alert matching
- Notification delivery

Matching and delivery run asynchronously. Initially, the application persists work in SQLite and processes it with hosted background services. The same event contracts can later move onto a broker if independent scaling is required.

## PoC technology stack

| Area | Technology | Purpose |
| --- | --- | --- |
| Frontend | React 19, TypeScript, Vite | A fast, clean single-page interface for user and admin flows. |
| Frontend routing | React Router | Separates public, user, and administrator views. |
| Frontend styling | Plain CSS/CSS modules | Keeps the UI minimalist without committing to a large component framework. |
| Backend | .NET 10, ASP.NET Core Web API | HTTP API, application modules, and integration boundary. |
| Authentication | ASP.NET Core Identity + JWT bearer authentication | User registration/sign-in and API authentication. |
| Authorization | ASP.NET Core role-based authorization | `User` and predefined `Admin` roles protect user and admin CRUD operations. |
| Persistence | EF Core 10 with SQLite | Local PoC database, migrations, and relational data access. |
| Data-access boundary | Repository interfaces with EF Core implementations | Keeps application logic independent from SQLite and the ORM implementation. |
| Background processing | `BackgroundService` / hosted services | Runs persisted matching and delivery work outside event-ingestion requests. |
| Validation | ASP.NET Core validation at the API boundary | Validates commands and normalized incoming events before persistence. |
| Email | SMTP adapter, implemented with MailKit | Sends Email notifications through a replaceable channel adapter. |
| Slack | Slack incoming-webhook adapter using `HttpClient` | Sends notifications to a webhook configured for a subscription. |
| Manual event source | REST endpoint, invoked by `curl` or Postman | Demonstrates and validates the end-to-end event-ingestion flow. |
| Testing | xUnit, ASP.NET Core integration tests | Verifies matching, authorization, ingestion, and delivery workflows. |

## Current event and notification flow

1. An admin manages alert topics and source-channel configuration; users register, sign in, and subscribe to topics.
2. A caller submits a normalized event to the REST ingestion endpoint using `curl` or Postman.
3. The ingestion adapter validates and stores the event plus matching work.
4. The alert-matching background service loads relevant topics and subscriptions, then creates notification/delivery work.
5. The delivery background service sends Email or Slack notifications and records each outcome.

The REST endpoint is only the first source adapter. Its output is the normalized event contract consumed by the matching service; the matching service does not depend on how an event arrived.

## Future-compatible components

These are not required for the PoC, but the selected boundaries allow them to be added incrementally.

| Need | Future component | Integration point |
| --- | --- | --- |
| Third-party event platforms | Webhook receiver, REST-polling, or WebSocket source adapters | Emit the existing normalized event contract. |
| Higher throughput or independent worker scaling | RabbitMQ | Carries `EventReceived` and `NotificationRequested` messages between modules. |
| Replayable streams or many downstream consumers | Kafka | Carries the same event contracts as a durable distributed event log. |
| Production relational database | PostgreSQL or SQL Server EF Core provider | Replaces the SQLite provider behind repositories and EF Core configuration. |
| Faster shared state or rate limiting | Redis | Optional cache, distributed locks, or rate-limit support. |
| More delivery options | Teams, SMS, push, or generic webhook adapters | Implement the common notification-channel adapter contract. |
| Independent deployment | Extract matching and/or delivery into services | Preserve API and event contracts; connect through the event-processing bus. |

The reference diagram is [03-current-plan.puml](03-current-plan.puml). The immediate implementation target remains intentionally small: a working REST ingestion request triggers asynchronous topic matching and an Email or Slack notification, with the result visible to an administrator.
