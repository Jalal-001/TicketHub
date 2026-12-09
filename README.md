# TicketHub

A ticket sales API built as a hands-on practice project for concurrency control, transactions and data consistency in a high-contention domain (seat reservation). Work in progress.

**Stack:** C#, .NET [version], ASP.NET Core, EF Core, SQL Server, Docker Compose

## Why this project

Selling a limited resource (a seat) is a classic race-condition problem. This project is about building it properly and measuring the trade-offs instead of picking a strategy by default.

## Highlight: concurrency control for seat reservation

The core question: what happens when many requests try to reserve the same seat at once?

- **Naive implementation:** a domain check (`Status == Available`) against a stale in-memory copy. In a test with 50 concurrent requests for one seat, **21 reservations were created** (check-then-act race, lost update).
- **Optimistic locking (`rowversion`):** conflict detected at write time via `DbUpdateConcurrencyException`, mapped to `409 Conflict`.
- **Pessimistic locking (`UPDLOCK`):** concurrent requests queue on the row; correct, but throughput suffers when work happens inside the lock.
- **Atomic conditional `UPDATE`:** check and write in one statement (`... WHERE Id = @id AND Status = 'Available'`), conflict detected by affected row count.
- **Last line of defense:** filtered unique index on active reservations per seat.

Local benchmark (50 concurrent requests, one seat, 200 ms of work per request), indicative only:

| Strategy | Time |
|---|---|
| Atomic conditional UPDATE | ~1 s |
| Optimistic (`rowversion`) | ~1.6 – 4 s |
| Pessimistic (`UPDLOCK`) | ~11 – 12.7 s |

The decision and trade-offs are documented in [ADR 0001](docs/adr/0001-[file-name].md).

## Design notes

- Layered structure: [Domain / Application / Infrastructure / Api — adjust to your actual projects]
- Domain rules live in the entities (e.g. `Seat.Reserve()`); the database enforces them under concurrency.
- `IUnitOfWork` maps `DbUpdateConcurrencyException` to an application-level `ConflictException`, so handlers and endpoints stay free of EF details.
- Two different conflicts use the same `409` status but different error codes: `Concurrency.Conflict` (technical, may retry) and `Seat.NotAvailable` (business outcome, do not retry).
- Time is injected via `TimeProvider` (testable, UTC).
- Architecture decisions are recorded as ADRs in `docs/adr/`.

## Status and roadmap

- [x] Phase 0: solution and Docker setup
- [x] Phase 1: [what it covered]
- [x] Phase 2: concurrency and locking (optimistic, pessimistic, atomic update, ADR)
- [ ] Next: [Redis caching, Keycloak authentication — only what you actually plan]

## Run locally

```bash
# [replace with the real commands]
docker compose up -d
dotnet run --project src/[Api project]
```

[Short note on required environment variables / `.env.example`.]

## Notes

This is a learning project. Decisions and measurements are documented so the reasoning is visible, not just the code.
