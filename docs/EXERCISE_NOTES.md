# Exercise Notes (Instructor Reference)

This repository was built specifically to support the four exercises in the Leon Medical
Centers AI-Powered Development Program. It is **synthetic and non-production** — safe for
participants to explore, modify, and break.

## Mini-Exercise 1 (Session 1)

**File:** `src/Api/Services/AppointmentService.cs`

The class-level and several method-level XML doc comments are missing. Participants ask
Claude Code to explain the class, then add a docstring to one method (e.g.
`GetUpcomingForPatientAsync`). Good first task: small, low-risk, easy to review.

## Exercise 2 (Session 2)

**Part A — Explore:** point participants at the whole `src/Api` folder — it's larger and
less familiar than what they saw in Session 1. Ask Claude Code to explain how
`Controllers`, `Services`, and `Data` relate.

**Part B — Generate unit tests:** `tests/LeonMC.CareScheduler.Tests/Services/AppointmentServiceTests.cs`
intentionally has no coverage for `HasConflictAsync` or the overlap-checking logic inside
`ScheduleAsync`. Ask Claude Code to generate tests for one of these. Watch for whether
generated tests actually cover the back-to-back and fully-contained overlap edge cases
noted in the `TODO` at the bottom of the test file — a shallow generated test will miss them.

**Part C — Refactor:** `AppointmentService.cs` has near-duplicate overlap-checking logic in
`HasConflictAsync` and `ScheduleAsync` (flagged with a `NOTE (training exercise...)`
comment in the file). A well-scoped refactor extracts one shared private method, e.g.
`IsOverlapping(DateTime, DateTime, DateTime, DateTime)`.

## Mini-Exercise 3 (Session 3)

**File:** `src/Api/Services/ReportingService.cs`

Task: "Add a method that returns provider utilization summaries for a given date range."
`GetProviderUtilizationAsync` already exists as the answer key — for the exercise, either
comment it out and have participants regenerate it, or point them at a variant task (e.g.
add a similar summary grouped by visit type) so Codex and Claude Code are both solving
something genuinely new. Compare the experience of running the same prompt through both
tools.

## Capstone Lab — Exercise 4 (Session 4)

**Suggested task:** extend `ReportsController` with a new endpoint (e.g. cancellation-rate
by provider), using either tool, and apply Session 4's code review and data-handling
standards. A secondary, smaller capstone option: extract the shared HTTP error-handling
logic duplicated in `src/ClientApp/src/app/services/patient.service.ts` and
`appointment.service.ts` into one helper.

Either option gives participants a real, end-to-end task: explore, implement, test, and
review — the full arc of the program.

## Data handling reminder

Every seed value in `src/Api/Data/SeedData.cs` and every example in `sql/schema.sql` is
fabricated. Reinforce in Session 4 that this is what "non-production sample code" looks
like in practice, and that the same discipline applies to any real Leon Medical Centers
codebase after the program ends.
