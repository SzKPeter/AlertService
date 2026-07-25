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
