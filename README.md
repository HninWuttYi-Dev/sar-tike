# 📮 SarTike (စာတိုက်) — MediatR Pub/Sub & Audit Logging Demo

**SarTike** is a small, production-style .NET 10 + React demo that teaches the **MediatR Notification (Publish/Subscribe)** pattern and **atomic audit logging** using a post-office metaphor.

- **Sender (`LetterService`)** writes a letter and hands it to the post office counter. It **never** hands the letter directly to the receiver and **never** references audit, delivery, or notification code.
- **Post Office (`IPublisher.Publish`)** announces *"a letter was accepted"* (`LetterSentEvent`) to independent **Departments (Handlers)**:
  - `LetterAuditHandler` — records a `Sent` entry in the history book
  - `LetterDeliveryHandler` — moves the letter into the receiver's mailbox (`Delivered`) and records a `Delivered` entry
  - `LetterNotifyHandler` — records a `Notified` entry, **only if** the sender asked for it
- Adding or deleting a department (for example, deleting `LetterNotifyHandler.cs`) requires **zero** edits to `LetterService.cs`.

---

## Tech Stack

- **.NET 10**, ASP.NET Core Controllers, **EF Core 10** with **SQLite**
- **MediatR `12.5.0`** (Apache-2.0) — pinned to 12.x because MediatR 13+ requires a commercial licence key
- **OpenAPI + Scalar UI** at `/scalar/v1` in Development
- **xUnit + `Microsoft.AspNetCore.Mvc.Testing`** with an open in-memory SQLite connection
- **React + Vite + TypeScript** in `frontend/` with a Looseleaf / paper sticky-note UI and Myanmar font (`Padauk` / `Noto Sans Myanmar`)

---

## How to Run

### 1. Run the API
```bash
dotnet run --project backend/src/SarTike.Api
```
- API listens on `http://localhost:5093` (see `backend/src/SarTike.Api/Properties/launchSettings.json`).
- Scalar API docs: `http://localhost:5093/scalar/v1`
- In Development, `EnsureCreated()` creates `SarTike.db` and seeds 4 people (`ဦးမောင်မောင်`, `မမေ`, `ကိုအောင်ကျော်`, `မအေးအေး`). If you change the database schema (such as adding `TblAuditLog.Sequence`), delete any stale `SarTike.db` file before restarting.

### 2. Run the Tests
```bash
dotnet test backend/SarTike.sln
```

### 3. Run the Frontend (`frontend/`)
```bash
cd frontend
npm install
npm run dev
```
- Opens at `http://localhost:5173` (`strictPort: true` is enabled in `frontend/vite.config.ts`, so stop any other dev server using port `5173` first).
- Vite proxies `/api/*` to `http://localhost:5093` (or set `VITE_API_URL` if hosting the API elsewhere).
- Uses Looseleaf components (`Card`, `Paper`, `Tape`, `Button`, `Input`, `Textarea`, `Select`, `Checkbox`, `Badge`, `Alert`) installed via `shadcn`.

---

## Event Flow (Unit of Work)

```mermaid
flowchart LR
    A[POST /api/letters] --> B[LetterService.SendAsync]
    B -->|Validates via LetterValidationPolicy| C{Valid?}
    C -->|No| R[Publish LetterRejectedEvent]
    R --> R1[LetterRejectedAuditHandler]
    R1 --> RS[SaveChangesAsync - audit row only]
    C -->|Yes: BeginTransactionAsync| D[Stage TblLetter in ChangeTracker]
    D --> E[IPublisher.Publish LetterSentEvent]
    E --> H1[LetterAuditHandler -> Stage SENT]
    E --> H2[LetterDeliveryHandler -> Update Status + Stage DELIVERED]
    E --> H3[LetterNotifyHandler -> Stage NOTIFIED if requested]
    H1 & H2 & H3 --> F[Single SaveChangesAsync + CommitAsync]
    F --> G[GET /api/audit-logs & GET /api/people/id/mailbox]
```

**Unit of Work rule:** Handlers **only stage** changes on the shared scoped `AppDbContext` and **never** call `SaveChangesAsync`. `LetterService` owns the single `SaveChangesAsync` and database transaction, so either the letter *and* all department audit rows commit together, or nothing is saved on failure.

---

## Why Is X Separate?

- **`Dtos` vs `Tasks` (`Events/LetterEvent/`)**: `Dtos` hold plain immutable event facts (`LetterSentEvent`, `LetterRejectedEvent`) and pure mapping functions (`LetterEventMapper`). `Tasks` hold the I/O-bound handlers and lookups that react to those facts. Keeping events as pure data prevents circular dependencies.
- **`LetterEventMapper` (pure, testable)**: Formatting `"Status: AcceptedByPostOffice -> Delivered"` is a pure function with no database or MediatR dependencies, so unit tests can verify edge cases without mocking EF Core.
- **`PostOfficeLookup` (and why ChangeTracker-first)**: Handlers should not duplicate query logic. More importantly, when `LetterSentEvent` runs, `LetterService` has only called `dbContext.Letters.Add(letter)` and has **not** called `SaveChangesAsync` yet. A pure database query would return `null`. `PostOfficeLookup` checks `dbContext.ChangeTracker` first and falls back to SQLite, returning a tracked `TblLetter` so `LetterDeliveryHandler` can update its status before the single commit.
- **`AuditLogService` vs Handlers**: `AuditLogService` only knows how to stage a `TblAuditLog` (`Record`) and query history (`GetAllAsync`, `GetByTargetIdAsync`). It has **no MediatR dependency**, so the audit read/write API works independently of the event bus.
- **`Features` vs `Events`**: `Features/` holds vertical slices exposed to controllers (`Letters`, `People`, `AuditLog`). `Events/` holds asynchronous/decoupled reactions (`LetterEvent`). This makes it obvious which code handles HTTP requests and which code reacts to domain events.

---

## Honest Note: Pub/Sub vs. Classic GoF Mediator

Although the library is named **MediatR**, using `IPublisher.Publish(INotification)` with multiple `INotificationHandler<T>` classes is actually the **Publish/Subscribe (Observer)** pattern, not the classic Gang of Four (GoF) Mediator. In GoF Mediator, a central mediator coordinates two-way communication between colleagues that know the mediator; here, `LetterService` broadcasts a one-way event and neither knows nor waits for specific responses from the handlers. If you want classic request/response routing to a single handler, MediatR's `ISender.Send(IRequest<TResponse>)` is the alternative.

---

## Decisions & Assumptions

1. **MediatR `12.5.0`**: Pinned to 12.x (Apache-2.0) to avoid MediatR 13+ commercial licensing requirements.
2. **Sequential MediatR publishing**: Kept MediatR's default sequential publisher instead of `TaskWhenAllPublisher` because handlers share one non-thread-safe `AppDbContext`.
3. **12-char string IDs generated in code**: `Guid.NewGuid().ToString("N")[..12]` lets `LetterService` know `letter.Id` before `SaveChangesAsync`, enabling single-commit unit of work.
4. **UTC `DateTime` in SQLite**: EF Core SQLite cannot `ORDER BY DateTimeOffset`, so timestamps are stored as UTC `DateTime` and converted to `DateTimeOffset` only in API response DTOs.
5. **No EF Migrations for demo**: `EnsureCreated()` is used in Development because SQLite has limited `ALTER TABLE` support.
6. **Looseleaf UI**: `frontend/` uses the Looseleaf `@looseleaf` registry configuration in `components.json` with `Card`, `Paper`, `Tape`, `Desk`, `Envelope`, `Stamp`, `Button`, `Input`, `Textarea`, `Select`, `Checkbox`, `Badge`, and `Alert`.
