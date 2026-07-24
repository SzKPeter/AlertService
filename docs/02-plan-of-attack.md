# Plan of Attack

This plan derives from [Understanding the Problem](01-understanding-the-problem.md): administrators manage a shared topic catalogue, users subscribe to topics, synthetic events are matched to subscriptions, and notifications are sent by Email or Slack.

## Architecture decision

Use a **modular monolith with microservice-ready boundaries** for the PoC.

One deployable application is the fastest path to a working, traceable demo. Internally, keep the main concerns in separate modules with explicit interfaces and contracts: identity and access, topic management, subscriptions, event ingestion, alert matching, notifications, and administration. Each module should own its business logic and data-access abstractions so that it can later be sourced out into an independently deployable service without forcing a rewrite of the rest of the system.

Event matching and notification delivery run asynchronously, outside the HTTP request that receives an event. Initially, persisted work records and hosted background services are sufficient. The boundaries should use event-style contracts from the start—for example, `EventReceived`, `AlertsMatched`, and `NotificationRequested`—rather than direct coupling between modules.

This keeps the PoC simple while providing a credible scaling path. When workload, reliability, or independent deployment requirements justify it, the matching and notification modules can be extracted and connected through a message broker such as RabbitMQ. If the product needs high-throughput, replayable event streams or multiple downstream consumers, a distributed event-log platform such as Kafka can fit the same contracts. These technologies are not required for the first version; the design should make adopting them an infrastructure change rather than a domain rewrite.

## Technology direction

- **Backend:** .NET 10 Web API.
- **Authentication and authorization:** ASP.NET Core Identity with role-based authorization. Start with `User` and `Admin` roles.
- **Persistence:** Entity Framework Core with SQLite for the PoC.
- **Data access:** repository interfaces defined in the application/domain boundary and EF Core implementations in infrastructure. This prevents SQLite-specific concerns leaking into business logic and keeps a future database provider change contained.
- **Background work:** hosted background services backed by persisted work records. Event ingestion persists an event; matching and delivery happen asynchronously through event-style contracts. A message broker can replace the in-process handoff later without changing the application-level workflow.
- **Frontend:** a simple, clean React single-page application. It calls the Web API and provides separate user and admin areas.

## Main application areas

| Area | Responsibility |
| --- | --- |
| Identity | Registration/sign-in and role-based access control. |
| Topics | Admin CRUD for the database-backed topic catalogue. |
| Subscriptions | User selection of topics and Email/Slack delivery preferences. |
| Events | Normalized event-ingestion endpoint and synthetic-event generator. |
| Alert matching | Determines which enabled topic subscriptions match a new event. |
| Notifications | Creates delivery work and sends Email or Slack-webhook messages through channel adapters. |
| Administration | Visibility of topics, subscriptions, events, and delivery outcomes. |

## Delivery sequence

1. Create the .NET solution, React application, configuration conventions, and local development setup.
2. Establish the modular boundaries, EF Core data layer, SQLite migrations, repository abstractions, and Identity roles.
3. Implement admin topic management and the user topic catalogue/subscription flow.
4. Implement normalized event ingestion and a synthetic event generator for the demo.
5. Implement the rule engine that matches events to active topic subscriptions and persists notification work.
6. Implement asynchronous Email and Slack-webhook channel adapters, including delivery statuses and failures.
7. Build the minimalist React screens for users and administrators.
8. Add end-to-end tests and seed/demo data for the main scenario.

## Extensibility rules

- Treat event sources as producers of a normalized event contract; do not couple matching to the synthetic feed.
- Communicate between modules through explicit commands/events, not direct knowledge of another module’s implementation.
- Treat notification channels as adapters behind a common notification interface; Email and Slack are the first implementations.
- Keep the rule engine independent of HTTP, EF Core, and individual delivery providers.
- Store topic and subscription data relationally; use IDs and stable contracts rather than copying topic definitions into each subscription.
- Keep provider selection and connection strings in configuration so SQLite can be replaced by another EF Core-supported database later.
- Keep asynchronous messages versioned and idempotent so a future broker, retry mechanism, or extracted service can safely reprocess them.

The resulting first milestone is complete when an admin creates a topic, a user subscribes with Email or Slack, a synthetic matching event is generated, and the resulting delivery is visible in the admin view.
