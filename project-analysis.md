---
post_title: "Office Table Booking API - Comprehensive Analysis and Improvement SRS"
author1: "Project Maintainer"
post_slug: "office-table-booking-analysis"
microsoft_alias: "na"
featured_image: "https://example.com/images/office-booking.png"
categories: [analysis, architecture, api-design]
tags: [dotnet, aspnet-core, clean-architecture, serilog, swagger, ef-core]
ai_note: "Generated with AI assistance (Copilot)"
summary: "Full specification-driven analysis, requirements (EARS), design assessment, gaps, risks, and prioritized improvements for the Office Table Booking API."
post_date: "2025-10-09"
---

## Executive Summary

The Office Table Booking API is a .NET 8 layered application enabling users to view locations, list tables, check daily availability, create and cancel bookings. The codebase demonstrates solid separation of concerns (Controllers → Services → Repositories → EF Core) and structured logging with Serilog. However, several production-readiness and maintainability gaps exist: inconsistent file naming (controller misnamed), lack of global exception handling, absence of authentication/authorization, missing automated tests, limited validation (e.g., time zone handling), no domain events, and in-memory database (no persistence). This document provides a full SRS-style analysis with formalized requirements (EARS notation), design evaluation, risk register, and a prioritized improvement roadmap.

## Scope

Define current functional and non-functional characteristics, identify deficiencies, and propose actionable improvements (features, refactors, infrastructure, quality gates) aligned with a scalable, secure, observable production API.

## System Context

- Primary Actor: End-user client (web or mobile) interacting via HTTP JSON.
- External Systems: None currently (no identity provider, email, cache, or persistent DB).
- Runtime: ASP.NET Core 8, EF Core InMemory provider, Serilog (console + rolling file), Swagger UI (development only).

## Current Functional Overview

1. Locations
   - List all locations (with active table counts).
   - Retrieve location with tables.
   - Retrieve tables for a location.
2. Bookings
   - Check table availability (per location per day, returns tables and blocked slots).
   - Create booking (single user active booking rule).
   - Get booking by ID.
   - List user bookings.
   - Cancel booking (owner only).
3. Health Endpoint
   - Basic health status and timestamp.

## Assumptions

- User identity is passed as raw string fields (no authentication layer) – assumed trusted for MVP.
- UTC times are sent/received (implicit, not enforced via model binding or documentation).
- One-day availability query granularity (no partial-day capacity planning beyond reading existing slots).

## Stakeholders

- Users: Employees booking tables.
- Admins (future): Manage locations/tables, oversee utilization.
- Engineering / DevOps: Need observability, stability, extensibility.

## Formal Requirements (EARS Notation)

### Ubiquitous Requirements
- THE SYSTEM SHALL expose RESTful JSON endpoints for locations and bookings.
- THE SYSTEM SHALL validate request DTOs using data annotations.
- THE SYSTEM SHALL log structured events for significant operations (create, cancel, errors).

### Event-Driven Requirements
- WHEN a booking creation request is received, THE SYSTEM SHALL reject it if the user already has an active booking.
- WHEN a booking creation request overlaps an existing active booking for the same table, THE SYSTEM SHALL reject it with a conflict response.
- WHEN a cancellation request is issued by a non-owner, THE SYSTEM SHALL return unauthorized.
- WHEN a cancellation request targets a non-active booking, THE SYSTEM SHALL return a validation error.

### State-Driven Requirements
- WHILE a booking is active, THE SYSTEM SHALL treat its time window as unavailable for additional bookings on that table.

### Unwanted Behavior Requirements
- IF a request specifies a start time not earlier than end time THEN THE SYSTEM SHALL reject the request (400 Bad Request).
- IF a request specifies a start time in the past THEN THE SYSTEM SHALL reject the request.
- IF a resource (booking, location, table) is not found THEN THE SYSTEM SHALL return 404.

### Optional / Future Requirements (Proposed)
- WHERE authentication is enabled THE SYSTEM SHALL require JWT bearer tokens for protected endpoints.
- WHERE email notifications are configured THE SYSTEM SHALL send confirmation and cancellation emails.
- WHERE recurring bookings are enabled THE SYSTEM SHALL generate a series with conflict detection per instance.
- WHERE caching is available THE SYSTEM SHALL cache availability computations per (locationId, date) with invalidation on booking changes.

## Non-Functional Requirements (Current + Proposed)

| Category | Current State | Gap / Risk | Target Improvement |
|----------|---------------|-----------|--------------------|
| Security | No auth | Impersonation risk | Add ASP.NET Identity / external IdP + JWT |
| Data Persistence | In-memory | Data loss on restart | Migrate to relational DB (SQL Server / PostgreSQL) with migrations |
| Reliability | No retries or circuit breaking | External service expansion risk | Introduce Polly policies when integrating outbound services |
| Observability | Basic Serilog request logging | No correlation IDs / structured domain events | Add middleware for correlation + enrich logs with trace/context |
| Validation | Controller-level try/catch | Duplication, inconsistent responses | Global exception + problem details middleware |
| Performance | Simple EF queries | Potential N+1 in future expansions | Add projection DTO queries, caching tier |
| Scalability | Single instance in-memory | Horizontal scaling impossible | Stateless app + external DB + distributed cache |
| Testing | No automated tests | Regression risk | Unit tests, integration tests (WebApplicationFactory) |
| Documentation | Swagger + README | Missing versioning, error schema | Add API versioning, schema examples |
| Configuration | Hard-coded CORS policy name | Environment drift risk | Centralized config & restricted origins |
| Concurrency | No explicit locking | Race condition booking conflicts under load | Use DB constraints / row version or transactional checks |

## Domain Model Review

Entities: `Location`, `Table`, `Booking` are straightforward with time-based resource allocation. Missing concept: Business hours / blackout periods / booking durations or slot granularity.

## Architecture Evaluation

Strengths:
- Clear layering; repositories abstract EF specifics.
- DTO mapping isolated in services.
- Logging consistently applied.

Weaknesses:
- Lack of interface segregation for read vs write.
- Missing domain services for time-validations (embedded in service class) → limits reuse.
- No abstraction for clock (difficult to test time logic).
- Controller name/file mismatch: `WeatherForecastController.cs` contains `LocationsController` (confusing, violates convention). 

## Identified Defects / Inconsistencies

| ID | Type | Description | Impact | Proposed Fix |
|----|------|-------------|--------|--------------|
| DEF-001 | Naming | File `WeatherForecastController.cs` contains `LocationsController` | Maintainability | Rename file to `LocationsController.cs` and update project references |
| DEF-002 | Error Handling | Repetitive try/catch blocks in controllers | Boilerplate, inconsistency | Implement global exception & ProblemDetails middleware |
| DEF-003 | Validation | No guard for excessively long booking duration | Potential resource hoarding | Add max duration config (e.g., 12h) |
| DEF-004 | Time Logic | Uses `DateTime.UtcNow` directly in service | Hard to test | Inject `IDateTimeProvider` |
| DEF-005 | Availability | Availability returns entire day flagged if any slot booked | Overly coarse `IsAvailable` flag | Add computed free intervals / earliest available slot |
| DEF-006 | Booking Completion | Status never transitions to `Completed` | Stale active bookings | Background job or on retrieval classification |
| DEF-007 | CORS | AllowAnyOrigin in dev only but no production policy defined | Security risk if copied to prod | Add explicit production CORS configuration |
| DEF-008 | Observability | No correlation ID | Harder tracing across services | Add correlation middleware |
| DEF-009 | Persistence | InMemory only | Data volatility | Add real DB provider & migrations |
| DEF-010 | Testing | No test project | Regression risk | Add unit & integration test suites |

## Risk Register

| Risk | Likelihood | Impact | Mitigation |
|------|------------|--------|-----------|
| Fake user identity exploitation | High | High | Implement authentication & authorization policies |
| Race condition on overlapping bookings | Medium | High | DB constraint + transactional check + optimistic concurrency |
| Data loss (memory DB) | High | High | Migrate to persistent store |
| Logging volume growth | Medium | Medium | Add rolling retention & structured sinks (Seq / ELK) |
| Time zone confusion | Medium | Medium | Enforce UTC in contract + convert at boundaries |

## Proposed Enhancements (Backlog)

### Tier 1 (Foundation / High Value)
1. Authentication & Authorization (JWT + policy requiring user identity).
2. Persistence Migration (Add EF Core migrations, switch to SQL provider).
3. Global Exception Handling + ProblemDetails response contract.
4. Automated Tests (unit for services, integration for endpoints).
5. File Rename + Repository Cleanup (DEF-001).
6. Booking Duration Limits & Configurable Settings.
7. Clock Abstraction (`IDateTimeProvider`).

### Tier 2 (Scalability / UX)
8. Availability Endpoint Enhancements (return free intervals, next available time per table).
9. Background Task for Auto-Completing past bookings.
10. Caching (Redis) for daily availability queries.
11. Correlation & Distributed Tracing (TraceId middleware + OpenTelemetry export).
12. API Versioning (v1 namespace, prepare for v2 changes).
13. Rate Limiting (ASP.NET built-in middleware).

### Tier 3 (Engagement / Analytics)
14. Notification Integration (email or Teams webhook on booking create/cancel).
15. Admin CRUD for Locations/Tables (role-based access).
16. Metrics Dashboard (Prometheus scraping / OpenTelemetry Metrics).
17. Recurring & Multi-day Bookings.
18. Reporting (utilization percentages per location/table).

## Detailed Design Adjustments (Selected)

### Global Exception Middleware (Concept)
- Implement a middleware capturing unhandled exceptions.
- Map domain exceptions (InvalidOperationException, ArgumentException, UnauthorizedAccessException) to standardized ProblemDetails.
- Log with structured metadata (EventId, CorrelationId, UserId).

### Concurrency Control
- Add unique filtered index: (TableId, StartTime, EndTime, Status=Active) or constraint logic using a range overlap check enforced in application plus transaction.
- Wrap booking creation in a transaction, re-check availability just before commit.

### Availability Algorithm Enhancement
- Compute gaps between sorted `UnavailableSlots` and produce `FreeSlots` collection.
- Support optional query parameters: `startTime`, `endTime`, `slotLengthMinutes`.

### Status Auto-Completion
- On read operations OR via scheduled background service, mark bookings whose `EndTime < UtcNow` and `Status == Active` as `Completed`.

### Observability Additions
- CorrelationId middleware: check `X-Correlation-ID` header or generate GUID; enrich Serilog context.
- Structured log enrichment: add `UserId`, `Endpoint`, `ElapsedMs`.

## Data Model Changes (Proposed)

| Change | Rationale | Impact |
|--------|-----------|--------|
| Add Booking.MaxDurationHours (config value) | Prevent monopolization | Validation layer |
| Add Booking.LastStatusTransitionUtc | Auditing | Minor migration |
| Add Table.IsBookableWindow (business hours model) | Business constraints | New table or config table |

## API Contract Additions

- `GET /api/bookings/{id}` unchanged but include computed `IsPast` flag.
- `GET /api/locations/{id}/availability?date=YYYY-MM-DD&slotLength=30` (new) returning `freeSlots`.
- ProblemDetails error schema standardized across failures.

## Testing Strategy

| Layer | Tests |
|-------|-------|
| Services | Booking conflict detection, cancellation rules, availability computation |
| Repositories | Data retrieval filters (active tables only) |
| Controllers | AuthZ (future), model binding validation |
| Integration | Booking lifecycle (create → conflict → cancel) |
| Performance (optional) | Load test availability endpoint |

## Edge Case Matrix (Samples)

| Scenario | Expected Behavior |
|----------|-------------------|
| Booking exactly adjacent (End == Start next) | Allowed (no overlap) |
| Booking same start & end | Reject (duration zero) |
| Cancel already cancelled | 400 with message |
| Create booking spanning midnight | Supported if End > Start and within rules |
| Availability request future date | Return tables & slots (possibly empty) |
| Availability request past date | Either allow read or optionally reject (design decision) |

## Task Plan (Initial Sprint Extract)

| Task ID | Title | Description | Priority | Est. |
|---------|-------|-------------|----------|------|
| T1 | Rename Controller File | Rename WeatherForecastController.cs → LocationsController.cs | High | S |
| T2 | Add Global Exception Middleware | Unified error handling & ProblemDetails | High | M |
| T3 | Introduce IDateTimeProvider | Abstract time dependency | High | S |
| T4 | Add Max Booking Duration Validation | Config + validation rule | High | S |
| T5 | Add Unit Test Project | xUnit project + core service tests | High | M |
| T6 | Persistence Migration | Switch to SQL + migrations scaffold | High | L |
| T7 | Concurrency Safeguard | Transactional re-check + unique index | High | M |
| T8 | Enhanced Availability Output | Add free slot computation | Medium | M |
| T9 | Correlation Middleware | Add request ID handling | Medium | S |
| T10 | Status Auto-Completion | Background hosted service | Medium | M |

## Prioritization Rationale

Security, data integrity, and correctness (auth, persistence, concurrency) precede UX enhancements (availability richness) and observability enrichments.

## Acceptance Criteria (Samples)

- AC-BOOK-CREATE-1: GIVEN a user with no active booking WHEN a valid booking is submitted THEN status 201 and booking returned with Status=Active.
- AC-BOOK-OVERLAP-1: GIVEN an active booking exists for same table overlapping requested time WHEN second booking attempted THEN 409 Conflict.
- AC-BOOK-CANCEL-1: WHEN user cancels their active booking THEN booking status changes to Cancelled and CancelledAt populated.
- AC-AVAIL-1: WHEN availability requested for date with bookings THEN response includes tables plus each table's unavailable and free slots sorted.

## Implementation Guidelines

- Keep validation in dedicated validators (FluentValidation) to reduce controller clutter.
- Use minimal mapping (Mapster or AutoMapper) if mappings expand.
- Maintain idempotency of cancellation (second cancel returns 400 not found/invalid state clearly).
- Ensure UTC normalization at API boundary.

## Observability & Monitoring Plan

- Metrics: request duration histogram, booking creation count, conflict count.
- Logs: structured with correlation ID, user ID, endpoint, latency.
- Traces: OpenTelemetry exporter (OTLP) to backend (Jaeger/Tempo) for latency analysis.

## Security Considerations

- Input validation: ensure no over-posting (DTOs already restrict fields).
- Threat: user forging another user's ID → mitigate with authenticated principal mapping.
- Future: implement role-based policy (Admin vs User).

## Deployment Considerations

- Containerization: multi-stage Dockerfile (build, publish, runtime) with non-root user.
- Configuration: environment variables for connection strings and secrets (do not commit secrets).
- Migrations: run `dotnet ef database update` at startup if safe (or manual gating).

## Technical Debt Register

| Debt ID | Description | Impact | Planned Resolution |
|---------|-------------|--------|--------------------|
| TD-001 | Hard-coded time usage | Test fragility | Add IDateTimeProvider (T3) |
| TD-002 | Repetitive try/catch | Boilerplate | Global middleware (T2) |
| TD-003 | In-memory DB | Data loss | Migration (T6) |
| TD-004 | Over-simplified availability flag | Poor UX | Enhanced slots (T8) |

## Decision Records (Compressed)

- Decision: Maintain layered architecture | Rationale: Clarity & testability | Impact: Slight verbosity | Review: On domain complexity growth.
- Decision: Introduce background service for completion | Rationale: Keep reads cheap | Impact: Additional infra | Review: After load tests.

## Completion & Confidence

Confidence Score: 90% (Codebase small, domain clear, improvements well-scoped; remaining ambiguity around future auth integration and scheduling complexity.)

## Next Steps

1. Apply DEF-001 (rename file) early to avoid merge conflicts.
2. Implement T2-T4, add test project baseline.
3. Plan migration to persistent store before feature expansion.
4. Introduce observability and performance diagnostics ahead of scale tests.

## Appendix: Sample ProblemDetails Response

```json
{
  "type": "https://example.com/problems/booking-conflict",
  "title": "Booking Conflict",
  "status": 409,
  "traceId": "00-b3c2...",
  "detail": "Table is not available for the requested time period",
  "instance": "/api/bookings"
}
```

## Appendix: Suggested IDateTimeProvider Interface

```csharp
public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}

public sealed class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
```

## Appendix: Free Slot Computation (Pseudo-Code)

```csharp
var dayStart = date.Date;
var dayEnd = dayStart.AddDays(1);
var slots = bookings.OrderBy(b => b.StartTime).Select(b => (b.StartTime, b.EndTime));
var cursor = dayStart;
var free = new List<(DateTime start, DateTime end)>();
foreach (var (s, e) in slots)
{
    if (cursor < s) free.Add((cursor, s));
    cursor = cursor < e ? e : cursor;
}
if (cursor < dayEnd) free.Add((cursor, dayEnd));
```

---

End of Analysis Document.