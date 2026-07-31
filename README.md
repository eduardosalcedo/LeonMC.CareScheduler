# LeonMC.CareScheduler (Training Sample)

**Synthetic training repository for the Leon Medical Centers AI-Powered Development Program.**
All patient names, appointments, and provider data in this repository are fabricated for
training purposes only. **No real Leon Medical Centers systems, patient data, or protected
health information (PHI) are used anywhere in this repository.** Do not connect this project
to production systems or real data sources.

## What this is

A small, realistic care-coordination scheduling application, built to match Leon Medical
Centers' technology stack, so exercises feel like real day-to-day work:

- **API**: ASP.NET Core Web API (C#) — appointments, patients, and a reporting endpoint
  styled after a data-lake / Tableau-source summary feed
- **Data access**: Entity Framework Core, code-first, against a local SQLite file by default
  (swap the connection string in `appsettings.json` to point at SQL Server — see below)
- **Frontend**: Angular — an appointment list and patient list consuming the API
- **Database**: `sql/schema.sql` — representative SQL Server DDL for the same model, for
  SQL-querying practice
- **Tests**: xUnit project with partial coverage — intentionally incomplete (see Exercise Map)

## Running it locally

### API
```bash
cd src/Api
dotnet restore
dotnet run
```
The API runs on `https://localhost:5001` by default and seeds synthetic sample data on first run.

### Frontend
```bash
cd src/ClientApp
npm install
npm start
```

### Using SQL Server instead of SQLite
Update the `ConnectionStrings:Default` value in `src/Api/appsettings.json` to a SQL Server
connection string, then run:
```bash
dotnet ef database update
```

## Exercise Map

This repository is used progressively across the four program sessions. See
`docs/EXERCISE_NOTES.md` for the full instructor-facing map of which files are relevant to
which exercise, and what each exercise is designed to surface.

| Session | Exercise | Where to look |
|---|---|---|
| 1 | Mini-Exercise 1 | `src/Api/Services/AppointmentService.cs` — add a docstring/XML comment |
| 2 | Exercise 2 (explore / test / refactor) | `src/Api/Services/AppointmentService.cs`, `tests/` |
| 3 | Mini-Exercise 3 (Codex vs. Claude Code) | `src/Api/Services/ReportingService.cs` |
| 4 | Capstone Lab | `src/Api/Controllers/ReportsController.cs`, `src/ClientApp/src/app/services/` |

## Known rough edges (intentional)

This project is written to give participants real things to find, test, and improve — not as
an example of best practice. See `docs/EXERCISE_NOTES.md` for a full list.
