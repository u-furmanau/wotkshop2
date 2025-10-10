---
post_title: "Office Table Booking UI Technical Design"
author1: "Your Name"
post_slug: "office-table-booking-ui-design"
microsoft_alias: "youralias"
featured_image: "https://example.com/design.png"
categories: [software, design]
tags: [architecture, ui, react]
ai_note: "Initial draft generated with AI assistance and human review."
summary: "Architecture and component design for the web UI implementing the Office Table Booking requirements."
post_date: "2025-10-10"
---

## 1. Architecture Overview

A client-side single-page application (SPA) built with React + TypeScript. State management via React Query (server state) plus Context/Reducer for ephemeral UI state (selected location/date). Component-driven modular structure with feature folders.

### Layers
- Presentation: Pages & Components (LocationListPage, LocationDetailPage, AvailabilityPanel, BookingForm, UserBookingsPage)
- State/Data: React Query hooks (`useLocations`, `useLocation`, `useAvailability`, `useCreateBooking`, `useCancelBooking`, `useUserBookings`)
- Services/API: Thin fetch wrapper with typed request/response models and error normalization.
- Utilities: Date/time helpers, validation, caching strategies beyond React Query defaults (stale time adjustments).

## 2. Data Flow

1. User navigates to Locations list → `useLocations` issues GET /api/Locations, caches for 5 min (PERF-1).
2. Selecting a location → `useLocation(id)` GET /api/Locations/{id} to fetch tables (LOC-2) plus context update.
3. Choosing a date triggers `useAvailability(locationId, date)` POST /api/Bookings/availability with body { locationId, date } and populates each table's unavailable slots (AV-1).
4. Booking form submission posts to /api/Bookings; on success invalidates user bookings & availability queries (BK-* & AV-* consistency).
5. Cancel booking triggers PUT /api/Bookings/{id}/cancel?userId=; on success optimistic update removes/changes status locally then refetch (CN-*).

## 3. Component Hierarchy (Simplified)

App
 ├─ NavigationBar (UX-1)
 ├─ Routes
 │   ├─ LocationsListPage
 │   │    └─ LocationCard*
 │   ├─ LocationDetailPage
 │   │    ├─ LocationHeader
 │   │    ├─ DatePicker (Availability date) (AV-1)
 │   │    ├─ AvailabilityPanel
 │   │    │    └─ TableAvailabilityCard*
 │   │    └─ BookingDrawer / Dialog (BookingForm)
 │   └─ UserBookingsPage
 │        ├─ BookingFilters (UB-3)
 │        └─ BookingList
 │             └─ BookingListItem*
 └─ ErrorBoundary (ERR-2)

* Denotes repeated list item component.

## 4. Key Hooks / API Service Contracts

`GET /api/Locations` → LocationSummaryDto[]  (maps to type LocationSummary)
`GET /api/Locations/{id}` → LocationDto (includes tables)  (LocationDetail)
`POST /api/Bookings/availability` body { locationId:number, date:string(ISO) } → AvailableTableDto[]
`POST /api/Bookings` body CreateBookingDto → BookingDto
`PUT /api/Bookings/{id}/cancel?userId=...` → BookingDto (updated)
`GET /api/Bookings/user/{userId}` → BookingDto[]

All responses normalized via `handleApiResponse(response)` returning either `Success<T>` or `ApiError` with shape: { status:number; message:string; fieldErrors?: Record<string,string>; }

## 5. State Management Strategy

- React Query provides caching, retry, background refresh. Stale times:
  - Locations: 5 min (300000 ms) (PERF-1)
  - Availability: 60 s (PERF-2)
  - User bookings: 30 s (freshness acceptable)
- React Context: `SelectionContext` with { locationId, date } and actions setLocation(id), setDate(date) (UX-2).
- Optimistic updates: Cancellation mutates booking status to Cancelled immediately (CN-2) with rollback on failure (ERR-1/2 patterns).

## 6. Error Handling Model

Central `useApiError()` hook translating fetch failures into toast notifications and form-level messages. Mapping table:
- 400 → fieldErrors to form; generic message for non-field (ERR-1)
- 401/403 → auth message (future) or unauthorized cancel attempt (CN-3)
- 404 → resource removed toast + cache invalidation (CN-4)
- 409 → conflict banner distinguished by message substring for active booking vs slot conflict (BK-3, BK-4)
- 500 → generic error + retry CTA (ERR-2)
- Network error/offline → offline banner & queued retry (ERR-3)

## 7. Accessibility Considerations

- Semantic HTML: `<nav>`, `<main>`, `<section>`.
- Focus management: After modal open focus first field; on validation error focus first invalid input (A11Y-3).
- ARIA: `role="dialog"` with labelledby/id for Booking dialog; live region for async error banners.

## 8. Performance Considerations

- Code splitting: Lazy load UserBookingsPage.
- Memoization: Derived availability transformations.
- Request dedupe: React Query prevents duplicate in-flight requests.
- AbortController: Cancel availability fetch when date changes rapidly (UX-3).

## 9. Security & Validation

- Client-side length limits mirroring DTO attributes (SEC-2).
- Escaping user-provided Notes using React auto-escaping; no dangerous HTML injection (SEC-1).
- Future: Token-based auth; store token in httpOnly cookie.

## 10. Sequence Descriptions (Narrative)

### Booking Creation Flow
1. User clicks "Book" on TableAvailabilityCard → open BookingDialog with pre-filled table id and time range selection.
2. User enters times; client validates (start < end, not past) (BK-1, BK-6).
3. Submit triggers mutation; button enters loading state (BK-2); request to POST /api/Bookings.
4. On 201: close dialog, toast success, invalidate availability + user bookings queries, highlight new booking (BK-5).
5. On 409 (active booking): show inline panel with existing booking summary and link to cancel (BK-3).
6. On 409 (table unavailable): highlight conflicting range (BK-4).

### Cancellation Flow
1. User clicks Cancel on booking list item (Active only) → ConfirmationDialog (CN-1).
2. On confirm: optimistic set status Cancelled; call PUT cancel endpoint.
3. On success: toast success (CN-2).
4. On 401: rollback status, show unauthorized (CN-3).
5. On 404: remove item; info toast (CN-4).

### Availability Fetch Flow
1. Date change triggers debounce (250ms) + abort prior request.
2. POST availability; show skeleton (AV-2/3).
3. On success: render each table with slots; mark tables with empty slots list as fully available (AV-4).

## 11. Component Props (Contracts - Key)

BookingFormProps: { table: TableSummary; defaultStart?:Date; defaultEnd?:Date; onSuccess(booking:Booking):void }
AvailabilityPanelProps: { locationId:number; date:Date }
TableAvailabilityCardProps: { table: TableAvailability; onBook(tableId:number, suggestedRange:TimeRange):void }
BookingListItemProps: { booking: Booking; onCancel(id:number):void }

## 12. Testing Strategy

- Unit: Utilities (date helpers), hooks (mock fetch), reducers.
- Component: Form validation, booking conflict resolution, cancellation optimistic update.
- Integration (Playwright): Core flows (create booking success, conflict, cancel booking, availability display).
- Accessibility tests: Axe automated scan on primary routes.

## 13. Mapping to Requirements

Each hook/component includes a JSDoc `@requirements` tag referencing IDs (e.g., `@requirements BK-1,BK-2`). Build script can parse for traceability.

## 14. Risks & Mitigations

| Risk | Impact | Mitigation |
|------|--------|-----------|
| Time zone ambiguity | Incorrect slot rendering | Introduce explicit TZ field later; keep UTC internally now |
| In-memory backend volatility | Lost data confusion | UI banner when zero locations after load (LOC-3) |
| Expansion to real auth | Refactor forms | Abstract user identity provider early |
| Conflict message parsing brittle | UX mismatch if server text changes | Move to structured error codes future |

## 15. Open Technical Decisions

1. Styling system (CSS Modules vs Tailwind) – propose Tailwind for rapid iteration; decision pending.
2. Date picker library selection – likely `react-day-picker` for accessibility.

## 16. Future Enhancements (Beyond MVP)

- Real-time updates via SignalR.
- Booking modification (reschedule) flow.
- Admin CRUD for locations & tables.
- Calendar view visualization.

## 17. Glossary

| Term | Definition |
|------|------------|
| Booking Slot | A reserved time interval for a table. |
| Availability | Computed set of open/blocked intervals for a date. |
| Optimistic Update | Client-side state change ahead of server confirmation. |

## 18. Approval

Pending Product & Engineering sign-off.
