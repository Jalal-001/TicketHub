# 0001. Seat reservation concurrency strategy

- Status: Accepted
- Date: 2026-12-08

## Context

Several users can try to reserve the same seat at the same time. The first implementation
loaded the seat, checked `Status == Available` in the domain (`Seat.Reserve()`) and saved.
This is a check-then-act race: concurrent requests read the same stale state, all pass the
check, and the last write wins (lost update).

Load test: 50 parallel requests to one seat, with a 200 ms delay between read and write to
widen the race window. Without protection, **21 reservations** were created for one seat.

Popular events will produce frequent conflicts on the same seats.

## Options considered

| Option | How it works | Total time (50 requests) | Result |
|---|---|---|---|
| No protection | Read, check in domain, save | — | 21 reservations ❌ |
| Optimistic locking | `rowversion` column; `UPDATE ... WHERE RowVersion = @original`; 0 rows → `DbUpdateConcurrencyException` → 409 | ~1.9 s | 1 reservation ✅ |
| Pessimistic locking | `SELECT ... WITH (UPDLOCK, ROWLOCK)` inside a transaction; others wait for commit | ~11 s* | 1 reservation ✅ |
| Atomic conditional update | `UPDATE Seats SET Status = 'Reserved' WHERE Id = @id AND Status = 'Available'`; 0 rows → 409 | ~1.1 s | 1 reservation ✅ |

\* The 200 ms work ran under the lock before the domain check, so every losing request
waited 200 ms while holding the lock. With fail-fast ordering it would be close to 1 s.

## Decision

**Optimistic locking (`rowversion`) + filtered unique index on active reservations.**

- No locks are held between read and write, so requests do not wait for each other in the
  application and there is no deadlock risk (important once one order reserves several seats).
- The reservation rule stays in the domain (`Seat.Reserve()`), following the rich domain
  model. The atomic update would move the rule into a SQL `WHERE` clause and bypass the domain.
- `RowVersion` protects every update of a seat (`Reserve`, `Sell`, `Release`), not only
  the reservation path.
- It scales with the number of seats: no locks are kept, so there is no lock memory and no
  lock escalation to a table lock. A conflict is detected only on the one row being written.
  Reading the seat map needs no locks at all.
- The filtered unique index `UX_Reservations_SeatId_Active` (`SeatId` where `Status = 'Active'`)
  is the last line of defence: the database rejects a second active reservation even if a
  code path is wrong. Violations (SQL 2601/2627) are translated to 409.

Optimistic locking is usually recommended for low contention. It is chosen here despite
frequent conflicts because a conflict means "the seat is taken": the losing request does not
retry, and the work done before `SaveChanges` is short (no external calls during reservation).

## Consequences

- Positive: no waiting or lock holding in the database; domain rule kept in one place;
  every seat update is protected; a database-level guarantee against double booking.
- Negative: losing requests do their work and then roll back. This stays acceptable only while
  the reservation path does no expensive work before `SaveChanges`. If expensive work is
  added (e.g. a payment call), revisit this decision.
- Two different 409 codes reach the client: `Concurrency.Conflict` (technical, retry may help)
  and `Seat.NotAvailable` (business, choose another seat).
- The pessimistic and atomic implementations stay in the code base for learning and
  comparison (`?mode=optimistic|pessimistic|atomic`). Optimistic is the default mode.
