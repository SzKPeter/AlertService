# Alert Service

An internal, source-agnostic alerting platform PoC. The current iteration establishes the runnable foundation: Identity, SQLite persistence, seeded alert topics, normalized REST event ingestion, and an asynchronous matching-work boundary.

## Run in VS Code

1. Open this repository in VS Code.
2. Run `npm install` in `frontend` once.
3. Select **Run and Debug** → **Debug Alert Service**.

The API starts on `http://localhost:5104` and the React frontend starts on `http://localhost:5173`.

For API-only debugging, select **Debug API**. The first launch creates `webapi/AlertService.Api/alert-service.db` and seeds these topics: Breaking News, Market News, and Natural Disasters.

## Local development administrator

The Development configuration seeds a local-only administrator:

- Email: `admin@alertservice.local`
- Password: `ChangeThisAdminPassword123!`

These credentials exist only to make the PoC immediately testable and must be replaced before any non-local deployment.

## Current API surface

- `GET /api/health` — public health check
- `POST /api/auth/register` — user registration
- `POST /api/auth/login` — JWT login
- `GET /api/topics` — authenticated list of enabled topics
- `POST /api/events` — administrator-only normalized event ingestion

The REST event endpoint is the current manual source adapter for `curl` or Postman. The next iteration will add the user subscription and admin topic-management flows.

## Resend email testing

The Resend adapter is configured in `webapi/AlertService.Api/appsettings.json`. Before testing, replace `Resend:ApiKey` and set `Resend:FromEmail` to a sender address that is valid for the Resend account. Do not commit a real API key.

When a user has saved an Email delivery address and subscribed to a topic, an administrator can submit a synthetic event in the same category. The asynchronous worker matches the category to enabled topics and sends one email per matching recipient. Restart the API after changing the Resend configuration.
