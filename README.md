# FieldGuide

FieldGuide is the backend for a field-service app. Supervisors publish **procedures**
(ordered work instructions, such as "replace an HVAC filter"). Technicians start a
**session** against a procedure, complete each step on site, attach photo evidence where a
step needs it, and the supervisor is notified when the job is done.

It is a small ASP.NET Core 8 Web API backed by SQLite. No Unity, no external services:
it runs entirely on your machine.

## Your task

You've just joined the team that owns this service. It's running in production.
Plan on about an hour, split into two parts.

### Part 1: pick up a ticket (about 40 minutes)

Choose **one** of the tickets below and fix it in a pull request. Work on a branch or fork;
editing in the GitHub web UI is fine.

Your PR should:

- fix the problem described in the ticket
- include a test that would have caught it, if you can
- explain in the description what was wrong, why your change fixes it, and anything you
  noticed but chose not to change

Keep the change focused. We'd rather see a small fix with a clear explanation than a large refactor.

#### FG-101: Pump seal inspections never finish

> Technicians running **Centrifugal pump seal inspection** say that after they pass every
> required step, the job still shows as in progress and the supervisor never hears about it.
> The **Replace HVAC air filter** procedure finishes normally.

#### FG-102: Some technicians can't start a job

> Pat O'Brien gets a server error every time they try to start a session. Everyone else on
> the crew is fine.

#### FG-103: Duplicate "job complete" notifications

> Supervisors sometimes get two or more "session completed" notifications for the same job,
> and the active-sessions count on their dashboard has been showing negative numbers.

#### FG-104: Flag overdue sessions

> Supervisors want to see at a glance which jobs are dragging on. Add an `isOverdue` field to
> the session returned by `GET /api/sessions/{id}`. A session is overdue when it is still
> active more than 4 hours after it started.

### Part 2: talk us through the codebase (about 20 minutes)

While you were in there, you'll have formed opinions about the rest of the code. Be ready to discuss:

- what worries you most, and why: what would actually go wrong, and for whom
- what you'd change first, given the team can't stop feature work for a rewrite
- what's good here and should be left alone or used as the pattern for everything else

### Tools

Use whatever you normally would, AI assistants included. If you do, tell us how you used them
and where you didn't trust what they said.

## Running it

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
dotnet build
dotnet test
dotnet run --project src/FieldGuide.Api
```

The API listens on `http://localhost:5080`. The database (`fieldguide.db`) is created and
seeded on first run in the folder you start it from. Delete it to start again.

When `FG_WEBHOOK_URL` / `FG_STORAGE_URL` are not set, notifications are written to
`outbox/notifications.log` and evidence photos are moved to `evidence/uploaded/`.

## API

| Method | Route | What it does |
| --- | --- | --- |
| `GET` | `/api/procedures` | List procedures |
| `GET` | `/api/procedures/{id}` | Get one procedure |
| `POST` | `/api/procedures` | Publish a new procedure |
| `POST` | `/api/sessions/start` | Start a session on a procedure |
| `GET` | `/api/sessions/{id}` | Get a session |
| `POST` | `/api/sessions/{id}/steps/{stepId}/complete` | Complete a step (optionally with evidence) |
| `POST` | `/api/sessions/{id}/abandon` | Abandon a session |
| `GET` | `/api/sessions/search?tech=&status=` | Search sessions |
| `GET` | `/api/sessions/active/count` | Number of active sessions |
| `GET` | `/api/metrics` | Event counters |
| `GET` | `/health` | Health check |

### Try it

```bash
# Start a session on the seeded "Replace HVAC air filter" procedure
curl -s -X POST http://localhost:5080/api/sessions/start \
  -H 'content-type: application/json' \
  -d '{"procedureId":"8c1d6a52-3f0e-4a8e-9d41-0b7f5d2c1a01","techName":"Dana Ruiz","techEmail":"dana@example.com"}'

# Complete step 1 (use the session id from the response above)
curl -s -X POST http://localhost:5080/api/sessions/<session-id>/steps/a0000000-0000-0000-0000-000000000101/complete \
  -H 'content-type: application/json' \
  -d '{"passed":true}'

# Step 2 needs a photo
curl -s -X POST http://localhost:5080/api/sessions/<session-id>/steps/a0000000-0000-0000-0000-000000000102/complete \
  -H 'content-type: application/json' \
  -d "{\"passed\":true,\"evidenceFileName\":\"filter.jpg\",\"evidenceBase64\":\"$(printf 'photo' | base64)\"}"
```

Seeded procedures:

- `8c1d6a52-3f0e-4a8e-9d41-0b7f5d2c1a01`: Replace HVAC air filter (3 steps, ids ending `101`–`103`)
- `8c1d6a52-3f0e-4a8e-9d41-0b7f5d2c1a02`: Centrifugal pump seal inspection (7 steps, ids ending `201`–`207`)

## Layout

```
src/
  FieldGuide.Core/   domain model, validation, shared utilities
  FieldGuide.Api/    ASP.NET Core API: controllers, services, data access
tests/
  FieldGuide.Tests/  NUnit + NSubstitute tests
```
