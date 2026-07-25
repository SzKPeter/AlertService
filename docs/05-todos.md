# Deferred TODOs

- Extract HTTP endpoint mapping from `webapi/AlertService.Api/Program.cs` into focused endpoint modules (for example, auth, topics, subscriptions, admin, and event-ingestion mappings). Keep `Program.cs` limited to application composition and middleware.
- Split the current background worker into separate alert-matching and notification-delivery services. Persist delivery attempts and outcomes before introducing retries.
- Implement the Slack webhook delivery adapter. User webhook configuration already exists; sending, error handling, and delivery status are still pending.
