> I have added the api key to the placeholder.
> The cleanup can wait. I would focus on actual result now as time is short.
> API mappings are also part of Program.cs which I would source out to a seperate automapper module. Note this as well. These should go to a list of TODOs.  Slack integration will not be ready as well. Note that too.
>
> Now I would like to try a curl command to test the event ingestion and the email service, and then wrap it up.

<details><summary>8 previous messages</summary>

> I’ll record the deferred cleanup items, then run the API and give you a safe curl sequence: authenticate as the seeded admin, submit a synthetic event matching a subscribed topic, and confirm the asynchronous Resend send from the API logs.
>
> <details><summary>Ran a command</summary>
>
> - Ran `rg --files docs webapi | rg 'TODO|todo|appsettings\.json|launchSettings' && sed -n '1,100p' webapi/AlertService.Api/appsettings.json && ss -lptn 'sport = :5104'`
>
> </details>
>
> The Resend configuration is present. I’ll keep the key out of any further output. I’m also adding a concise deferred-items list for the endpoint-mapping refactor and Slack delivery before starting the runtime test.
>
> <details><summary>Created a file, ran 2 commands</summary>
>
> - Wrote `./docs/05-todos.md` (+5 -0)
> - Ran `DOTNET_CLI_HOME=/tmp/alertservice-dotnet ASPNETCORE_ENVIRONMENT=Development ASPNETCORE_URLS=http://localhost:5104 dotnet run --project webapi/AlertService.Api/AlertService.Api.csproj --no-build --no-launch-profile`
> - Ran `curl --fail --silent --show-error http://localhost:5104/api/health`
>
> </details>
>
> The API is running. I’ll submit one synthetic `News` event as the seeded admin; it will be delivered to any users already subscribed to an enabled News topic with an Email destination. Please check the configured recipient inbox after the request returns `202 Accepted`.
>
> <details><summary>Ran 2 commands</summary>
>
> - Ran `curl --silent --show-error --fail --output /tmp/alertservice-admin-login.json --request POST http://localhost:5104/api/auth/login --header 'Content-Type: application/json' --data '{"email":"admin@alertservice.local","password":"ChangeThisAdminPassword123!"}'`
> - Ran `ALERTSERVICE_TOKEN=$(sed -n 's/.*"accessToken":"\([^"]*\)".*/\1/p' /tmp/alertservice-admin-login.json); curl --silent --show-error --include --request POST http://localhost:5104/api/events --header "Authorization: Bearer $ALERTSERVICE_TOKEN" --header 'Content-Type: application/json' --data '{"source":"resend-smoke-test","externalId":"resend-news-20260725-1","title":"Synthetic breaking-news alert","description":"This is a Resend email delivery smoke test from Alert Service.","category":"News","severity":"High","occurredUtc":"2026-07-25T13:10:00Z"}'`
>
> </details>
>
> The event was accepted and queued. I’ll now inspect the persisted work status to distinguish a completed delivery attempt from a retrying failure; this does not expose the Resend key or recipient details.
>
> <details><summary>Ran a command</summary>
>
> - Ran `sqlite3 webapi/AlertService.Api/data/alert-service.db "SELECT Status, COUNT(*) FROM BackgroundWorkItems GROUP BY Status;"`
>
> </details>
</details>

The synthetic Resend test event was accepted:

- Event ID: `ff05db5e-9afe-4471-9b9e-041d55f44310`
- Response: `202 Accepted`

It will send to users who have:

1. Subscribed to an enabled `News` topic.
2. Saved an Email destination in the UI.

To repeat the curl test, use a new `externalId` each time:

```bash
curl -sS -X POST http://localhost:5104/api/auth/login \
  -H 'Content-Type: application/json' \
  -d '{"email":"admin@alertservice.local","password":"ChangeThisAdminPassword123!"}'
```

Copy the returned `accessToken`, then:

```bash
curl -i -X POST http://localhost:5104/api/events \
  -H 'Authorization: Bearer YOUR_ACCESS_TOKEN' \
  -H 'Content-Type: application/json' \
  -d '{
    "source": "resend-smoke-test",
    "externalId": "resend-news-unique-id",
    "title": "Synthetic breaking-news alert",
    "description": "Resend delivery smoke test.",
    "category": "News",
    "severity": "High",
    "occurredUtc": "2026-07-25T13:10:00Z"
  }'
```

Check the configured recipient inbox; Resend delivery is asynchronous after the `202` response.

Deferred work is documented in [05-todos.md](./docs/05-todos.md): endpoint mappings moved out of `Program.cs`, matching/delivery worker separation, persisted delivery records, and Slack delivery.

Since this was a real API key used in a local configuration, rotate it after the smoke test if it has been exposed anywhere beyond your local environment.
