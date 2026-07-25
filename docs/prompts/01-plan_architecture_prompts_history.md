# Design and build alert system PoC

> Hi, I have the following feature design. I would like to discuss this first. Trying to brainstorm through the possible directions, issues. I have limited time for this, so I would prefer a working PoC with some loose ends with viable scalability. I share with you the requested feature:
>
>  Task: Feature Design &amp; Build from a Vague Brief Scenario A product manager has handed you the following brief — exactly as written, nothing more: "We want users to be able to set up alerts so they get notified when something important happens in the world — like breaking news, market movements, natural disasters, that kind of thing. Should work for both email and Slack. Make it flexible enough that we can add more channels later. We need an admin view too."

<details><summary>1 previous message</summary>

> I’ll first map the existing service enough to ground the discussion in what can realistically become a fast PoC, then I’ll propose a deliberately narrow first slice and the main design decisions.
</details>

The repository is a blank starting point, so we can shape the PoC around the product rather than retrofit an existing architecture.

I’d aim for a small but credible “alert pipeline”:

```text
event source → normalize & classify → match user rules → deduplicate/rate-limit
             → create deliveries → email / Slack adapters → delivery history + admin UI
```

My recommended PoC scope:

- Ingest a single generic event format via API, plus a seeded/demo event generator.
- Support alert rules based on:
  - category: `news`, `market`, `disaster`
  - topic/keyword
  - severity
  - optional market symbol and price-change threshold
- Support Email and Slack delivery.
- Let a user create, enable/disable, and delete their own rules.
- Provide a simple admin view for users, alert rules, recent events, and delivery success/failure.
- Persist events, rules, and delivery attempts in a relational database.
- Make delivery asynchronous from the outset, even if the PoC uses a simple in-process/background queue.

The most important product decisions to settle are these:

| Area | Fast PoC choice | Why it matters |
|---|---|---|
| Event sources | API + simulated events | Real news/market/disaster feeds each introduce authentication, licensing, normalisation, and reliability work. |
| Alert matching | Rule filters, no natural-language queries | Predictable and easy to explain; a text-query layer can sit on top later. |
| Slack connection | Incoming webhook per rule or user | Fastest integration, though OAuth is the better later-user experience. |
| Email | Transactional provider abstraction, sandbox implementation initially | Keeps the domain independent of a specific vendor. |
| “Breaking” | Severity assigned by the source/ingestion layer | Avoids pretending the PoC has editorial intelligence. |
| Admin | Operational read view, not a full back-office system | Enough to investigate misfires and delivery failures. |

A clean internal model would be:

- `Event`: normalized world occurrence: type, title, body, source, timestamp, severity, tags, optional market metadata.
- `AlertRule`: owner, filters, enabled state, selected channels.
- `Notification`: a match between event and rule, including its status.
- `Delivery`: one concrete send attempt per channel, with provider response/error and timestamps.
- `Channel`: an interface implemented by email and Slack, so SMS, Teams, push, or webhooks are additions rather than rewrites.

A few risks worth handling even in a loose PoC:

- Duplicate events and repeat notifications: use a source event ID plus a short deduplication window.
- Noisy rules: add per-rule cooldowns and a basic maximum-deliveries-per-hour guard.
- Slack webhook secrets: encrypt or at least isolate them from normal API responses and logs.
- Delivery reliability: make sends retryable and record failures; don’t send inside the HTTP request that receives an event.
- User safety/trust: every alert needs a clear source and timestamp, and email should include unsubscribe/disable capability.
- Market data: real-time prices can be licensed and costly; simulated data or delayed/free data is sensible for a PoC.

For scalability, I would avoid prematurely building a distributed event system, but preserve the seams:

- API service writes events/rules to Postgres.
- A worker claims pending notification jobs.
- Channel adapters are separate modules behind one interface.
- Matching becomes a worker task; it can later be partitioned by event category or tenant.
- Provider-specific throttles live in the channel adapter layer.

The biggest fork is whether this is primarily an internal alerting engine fed by your own systems, or a consumer-facing “world intelligence” product that must integrate third-party feeds. For limited time, I’d build the former’s engine with simulated/source-agnostic ingestion, then prove the end-to-end experience. It gives you a working product demo without betting the schedule on external-feed complexities.

Before building, I’d want your steer on just two items: should the PoC include real external data ingestion at all, and is Slack allowed to use per-user/per-rule incoming webhooks, or must it use Slack OAuth?

> So far this looks a solid plan. But first let's clear that I would go with internal alerting engine with synthetic news feed, which is source-agnositc. This fits better my goal to have a product demo. For Slack I would create a simple webhook to use per-user/per-rule incoming webhooks for now. Now let's summarize the request to get a better understanding of the plan we will need to make.

Confirmed direction: build an internal, source-agnostic alerting engine, demonstrated with synthetic world events. Slack uses incoming webhooks stored per alert rule. That keeps the demo focused on the product loop rather than external data integrations or OAuth.

## Refined request

Build a demo application where users can configure alerts for important world events and receive matching notifications by email or Slack.

The system must:

- Accept normalized incoming events from any source.
- Use a synthetic event feed for the demo.
- Match events to user-defined alert rules.
- Send notifications by Email and Slack incoming webhook.
- Be designed so future channels can be added without changing alert matching.
- Include an admin view of users, rules, events, and notification deliveries.

## Core user journeys

1. A user creates an alert:
   - “Notify me about high-severity natural disasters.”
   - Selects Email, Slack, or both.
   - For Slack, enters an incoming webhook URL.

2. A synthetic event enters the system:
   - Example: “Magnitude 7.1 earthquake near Japan,” category `disaster`, severity `critical`.

3. The system evaluates active rules:
   - Finds every matching rule.
   - Avoids duplicate or overly frequent alerts.
   - Creates notification and delivery records.

4. The user receives a readable message:
   - Event title, severity, category, source, timestamp, and link/reference if available.

5. An admin investigates:
   - Which events arrived.
   - Which rules matched.
   - Which deliveries succeeded, failed, or are pending.

## Recommended PoC rule model

Start with structured filters rather than natural-language alert creation:

```json
{
  "categories": ["disaster"],
  "minimumSeverity": "high",
  "keywords": ["earthquake", "tsunami"],
  "symbols": ["AAPL"],
  "minimumPriceChangePercent": 5,
  "cooldownMinutes": 30
}
```

Not every filter needs to apply to every category:

- News: category, keywords, severity.
- Disasters: category, geographic keywords/tags, severity.
- Markets: symbol, direction, percentage movement threshold.

This gives a flexible demo while keeping matching deterministic and easy to test.

## Minimum domain model

| Entity | Purpose |
|---|---|
| User | Owns alert rules. |
| AlertRule | A user’s filters, enabled state, and cooldown settings. |
| ChannelConfig | A rule’s delivery destination: Email or Slack webhook. |
| Event | Source-agnostic normalized occurrence. |
| Notification | An event matched to a rule. |
| Delivery | A per-channel attempt, including status and provider error. |

`ChannelConfig` should have a generic shape such as `{ type, settings }`, allowing later additions like Teams, SMS, push notifications, or generic webhooks.

## System shape

```text
Web UI / API
  ├─ User alert-rule management
  ├─ Admin operational screens
  └─ Event ingestion endpoint
             │
             ▼
       Database + job queue
             │
             ▼
    Matching / notification worker
      ├─ rule filtering
      ├─ deduplication
      ├─ cooldown enforcement
      └─ delivery creation
             │
             ▼
       Channel adapters
        ├─ Email
        └─ Slack webhook
```

For the PoC, the “job queue” can be database-backed or a simple application worker. The important point is that event ingestion and notification sending are separate, so a slow or failing webhook never blocks the API.

## Demo screens

- User alert list
- Create/edit alert form
- Synthetic event feed or “generate event” control
- Notification/delivery history for the user
- Admin dashboard:
  - recent events
  - users and alert rules
  - recent deliveries
  - failed deliveries with error details

## Explicitly deferred

- Real third-party feeds and their licensing/reliability concerns
- Slack OAuth and workspace installation
- Complex role/tenant administration
- Natural-language query parsing
- Advanced geographic matching
- User digest emails, escalation policies, and on-call schedules
- A distributed queue or streaming platform
- Provider-grade secret management beyond appropriate local/demo handling

## Build plan

1. Establish application skeleton, database, and basic user/admin authentication or demo identities.
2. Define the event, rule, notification, and delivery models.
3. Build alert-rule CRUD and channel configuration.
4. Add synthetic event ingestion/generation.
5. Implement matching, deduplication, cooldown, and persisted notification jobs.
6. Implement Email and Slack webhook adapters.
7. Build delivery history and the admin operational view.
8. Add seed data, failure scenarios, and a polished demo flow.

The key success criterion is: create an alert, generate a matching synthetic event, receive it in Slack/email, then verify the complete audit trail in the admin view.

> I like the system-shape so far.  Summarize the conversation in an md file called 01-understanding-the-problem.md. This md file should reflect on our conversation so that using that md file anyone could get to the same concluson what we have now.

<details><summary>2 previous messages</summary>

> I’ll capture the agreed product framing, decisions, scope boundaries, architecture, and PoC success criteria in a standalone design note so it can serve as the project’s shared starting point.
>
> <details><summary>Created a file</summary>
>
> - Wrote `./01-understanding-the-problem.md` (+172 -0)
>
> </details>
</details>

Created and verified [01-understanding-the-problem.md](./01-understanding-the-problem.md).

It records the original brief, decisions made, scope and exclusions, domain model, system shape, reliability considerations, delivery plan, and end-to-end PoC success criterion.

> From my part I have this assumption that it would be good to have the topics stored in the db, and in the admin view the admin should be able to add new alert topics (let's go with something simple now for the demo). The point would be that the admin can add new alerting topics in the admin view, which should be then stored in the DB, which then the users can subscribe to. Add this part tothe 01-understanding.the.problem.md file as well. It will be important in the upcoming plan and design doc.

<details><summary>3 previous messages</summary>

> I’ll add the topic catalogue as an explicit, database-backed capability: administrators define available topics, and user alert rules subscribe to those topics. I’ll keep the existing agreed filename (`01-understanding-the-problem.md`).
>
> The document is no longer present at the expected workspace path, so I’m locating it before editing to avoid creating a second, divergent version.
>
> <details><summary>Edited a file</summary>
>
> - Wrote `./docs/01-understanding-the-problem.md` (+37 -10)
>
> </details>
</details>

Updated [01-understanding-the-problem.md](./docs/01-understanding-the-problem.md).

It now makes topics a database-backed, admin-managed catalogue; defines user subscriptions to topics; adds the topic/subscription domain concepts, admin capabilities, historical traceability requirement, revised build plan, and updated end-to-end demo flow.

> This document is too long and mentions other topics as well . it should only focus on the problem which we want to understand. it should explain the requirement what we got, and how the problem is approached.

<details><summary>2 previous messages</summary>

> I’ll tighten it into a problem-understanding note only: original requirement, the chosen interpretation, the core actors and flow, and the design approach. I’ll remove implementation sequencing, detailed models, reliability mechanics, and deferred-feature lists.
>
> <details><summary>Created a file</summary>
>
> - Wrote `./docs/01-understanding-the-problem.md` (+51 -0)
>
> </details>
</details>

Reworked [01-understanding-the-problem.md](./docs/01-understanding-the-problem.md) into a concise 51-line problem statement.

It now focuses only on the requirement, the chosen PoC interpretation, admin-managed topics, the core user/event flow, the admin’s purpose, and the intended demo outcome.

> Now fill up the 02-plan-of-attack.md file as well. This should derive from the 01-understanding-the-problem.md.
>
> In this part I would like to see a more technologically detailed description on the plan and how to tackle it. Do not make it too long. Keep it simple and concise. This is an overall plan. I would put the architecture later in an UML file than an md file.
> My requirements are the following:
>
> I would like a .net 10 based webapi. authentication/authorization/background serivce/rule engine/matching alerts/notification service.
> For database I would use SQLite now with EFCore with simple repository pattern. This way the app stays DB agnostic and the DBs will be pluginable.
> I would like a simple, clean and minimalist react frontend.
> Keep future extensibility in mind for the plan, and also for the execution later.
> Before that we need to decide on what architecture suites our usecase the most.

<details><summary>2 previous messages</summary>

> I’ll add a concise technology plan that explicitly starts with an architecture choice. Given the bounded PoC and future extension goals, I’ll frame a modular monolith with clear module boundaries as the recommended decision—without turning the document into an architecture specification.
>
> <details><summary>Edited a file</summary>
>
> - Wrote `./docs/02-plan-of-attack.md` (+53 -0)
>
> </details>
</details>

Added [02-plan-of-attack.md](./docs/02-plan-of-attack.md).

It recommends a modular monolith as the best-fit architecture for this PoC: fast to build and deploy, while preserving clean boundaries for later extraction. It also covers the .NET 10 API, Identity roles, EF Core/SQLite repositories, persisted background processing, React frontend, delivery order, and extensibility rules.

> for simulating events I would like to be able to use curl or postman later on and provide a setup documentation, so that the user who builds / tries the app can send a simulated event and receive an email/slack notification. This does not need to go to the plan of attack now just let's circle back to this later.

Noted. We’ll treat this as a future setup/documentation requirement: expose a simple event-ingestion API that can be exercised via `curl` or Postman, with a documented sample payload that triggers Email/Slack notifications. I’ll keep it out of the plan document for now and return to it when we prepare the implementation and setup guide.

> You should reword the plan. I want the architecture to resemble that it was designed with the possibility of sourcing out the modules into microservices if needed. The matching and delivery happens asynchronously which is good, but it could be mentioned that later a distributed event store  like kafka or a message queue like rabbit mq could fit into this picture depending on our usecase. The main point is to keep it scalable.

<details><summary>2 previous messages</summary>

> I’ll reword the architecture section to make the intended evolution explicit: a modular monolith today, with independently deployable module boundaries, asynchronous contracts, and a clear path to RabbitMQ or Kafka when throughput or independent scaling warrants it.
>
> <details><summary>Edited a file</summary>
>
> - Wrote `./docs/02-plan-of-attack.md` (+8 -4)
>
> </details>
</details>

Reworded [02-plan-of-attack.md](./docs/02-plan-of-attack.md) around a “modular monolith with microservice-ready boundaries.”

It now specifies event-style contracts, asynchronous matching/delivery, extraction of matching and notification modules, RabbitMQ as a future broker option, Kafka for replayable high-throughput streams, and idempotent/versioned messages to support that transition safely.

> Create an UML from 01-understanding-the-problem.md and 02-plan-of-attack.md.
> only focus on the current plan.

<details><summary>2 previous messages</summary>

> I’ll create a PlantUML component diagram for the current PoC only: React, the modular .NET API, SQLite/EF Core, the hosted matching/delivery flow, and Email/Slack. It will intentionally exclude future microservice and broker options.
>
> <details><summary>Created a file</summary>
>
> - Wrote `./docs/03-current-plan.puml` (+72 -0)
>
> </details>
</details>

Created the current-PoC PlantUML component diagram: [03-current-plan.puml](./docs/03-current-plan.puml).

It covers only the current plan—React UI, .NET 10 API modules, SQLite/EF Core, asynchronous matching and delivery services, Email, and Slack webhooks—without future microservices, Kafka, or RabbitMQ.

> In the puml I don't think the synthetic event generator is at the right place, I would manually create events with curl or postaman as I mentioned earlier for validating whether the mechanism works. Remove that.
>
> Also, the current architecture could be rewired / grouped differently to be easier to comprehend.
>
> Grouping notification delivery service and alert matching service as async background services is correct as it is intended that way. The user should be able to manage which alerts they are interested in. Admins shall be able to manage topics ( which are the alerts the users can subscribe to). Admin operations is too vague now, we can keep that but make topic management part of that as it's a sub-operation of the overall admin operations. I would like to see that curl/postman requests can trigger the event ingestion.
>
> I would like to see the actual flow of how data will be processed.
>
> A simplified usecase.
> 1. There are alerts in the DB (news,market news, disasters) which users can subscribe to.
> 2. Users need email and pw to register
> 3. Admins are predefined now.
> 4. Admins should be able to create new channels/topics, delete or edit existing ones.
> 5. IAM is necessary for all the CRUD operations. Sligthly different view is served for admins and users.
> 6. There should be an endpoint where event ingestion can be triggered via curl/postman. The endpoints receives an alert, validates it, stores in db, then the Alert matching service start processing the alert. This part should be an adapter, so our alert matching service can listen to events from external sources. We only use curl/postman for manual evaluation/demo.

<details><summary>2 previous messages</summary>

> I’ll rework the diagram around the actual flow: authenticated user/admin management on one side, manual `curl`/Postman event ingestion through a source adapter on the other, then persisted asynchronous matching and delivery. The synthetic generator will be removed.
>
> <details><summary>Created a file, ran a command</summary>
>
> - Wrote `./docs/03-current-plan.puml` (+79 -0)
> - Ran `git diff --check && sed -n '1,240p' docs/03-current-plan.puml`
>
> </details>
</details>

Reworked [03-current-plan.puml](./docs/03-current-plan.puml).

It now shows:

- User registration/sign-in and subscription management
- Predefined admin sign-in with topic and channel management nested under admin operations
- IAM protecting the CRUD paths
- `curl`/Postman posting a normalized event to the event-ingestion adapter
- Validation and persistence, then asynchronous matching, then asynchronous delivery
- SQLite/EF Core as the current persistence mechanism
- Email and Slack webhook delivery adapters
- The ingestion adapter’s future role as the boundary for external event sources

The synthetic event generator has been removed.

> I'm still missing some important parts. This is basically an event ingestion platform. consider the curl/postman as one type of source. There could be multiple types of protocols depending on the event source platform. We should consider REST polling, Websockets, webhooks etc. whatever there is out there.
> This should be defnitiely abstracted and shown in the architecture diagram. The admins should be able to define these channels, altough regarding implementation I prefer to keep it simple now.

<details><summary>2 previous messages</summary>

> I’ll add a distinct event-source integration layer. It will show the manual REST endpoint as the current adapter, with webhook, REST-polling, and WebSocket adapters as pluggable source types that all normalize into the same ingestion contract. Admin management will distinguish source channels from notification channels.
>
> <details><summary>Created a file, ran a command</summary>
>
> - Wrote `./docs/03-current-plan.puml` (+107 -0)
> - Ran `git diff --check && sed -n '1,260p' docs/03-current-plan.puml`
>
> </details>
</details>

Updated [03-current-plan.puml](./docs/03-current-plan.puml) with an explicit event-source integration layer.

It now distinguishes:

- Current PoC source: REST ingestion from `curl`/Postman
- Future pluggable source adapters: webhook receiver, REST polling, and WebSocket consumer
- A shared normalized-event ingress contract
- Admin management of topics, source channels, and notification channels
- The full persisted asynchronous flow from validated event to matching to delivery

The diagram also clarifies that admins configure instances of supported source types; adding a completely new protocol still requires implementing its adapter.

> This is quite close to what I imagined.

Great — the current diagram now captures the core platform shape: configurable sources flowing through normalized ingestion, topic-based subscriptions, and asynchronous matching/delivery.

> One more thing I would include that the async background services could be used with an event processing bus. For future scalability.

<details><summary>3 previous messages</summary>

> Stream error
>
> Reconnecting 5/5
> unexpected status 503 Service Unavailable: {"error":"Too many concurrent requests","detail":{"code":"throttled","error_code":"throttled","message":"Too many concurrent requests","type":"throttled","source":"concurrency_limit"}}, url: wss://chatgpt.com/backend-api/codex/responses, cf-ray: a20a04bf3caaa5ef-VIE, request id: 17c65155-e1ed-474e-971f-723ac7b9fd2b, auth error: 503
>
> I’ll add the event-processing bus as an explicitly optional future scalability path, using the same event contracts between ingestion, matching, and delivery while leaving the current persisted-work flow intact.
>
> <details><summary>Edited a file, ran a command</summary>
>
> - Wrote `./docs/03-current-plan.puml` (+12 -0)
> - Ran `git diff --check && rg -n "Event-processing|EventReceived|NotificationRequested|Not required" docs/03-current-plan.puml`
>
> </details>
</details>

Added an optional future event-processing bus to [03-current-plan.puml](./docs/03-current-plan.puml).

It shows `EventReceived` and `NotificationRequested` contracts flowing through RabbitMQ or Kafka when independent scaling, retries, or higher throughput require it. The diagram keeps database-backed work as the current PoC approach.
