# BuildTrack — Operations & Reporting Portal

An internal-style portal backend for tracking residential development schedules, vendor milestones and department-level operational metrics. Reports that used to be assembled by hand in spreadsheets come straight from parameterized SQL Server stored procedures.

This is a personal reference implementation of a reporting pattern I have worked with; it uses an illustrative schema and no company data.

## Highlights

- **T-SQL reporting layer** — `usp_ProjectScheduleReport` (milestones done/overdue, next due date, optional department filter) and `usp_VendorPerformance` (on-time rate and average days late per vendor)
- **Covering indexes** on milestone due dates so the reports stay fast as history grows
- **ASP.NET Core minimal API** using Dapper to call the procedures
- **Schedule health rules** (On track / At risk / Late) in plain C#, covered by xUnit tests

## Tech stack

C# · .NET 8 · ASP.NET Core · Dapper · Microsoft SQL Server (SSMS) · xUnit · GitHub Actions

## Getting started

1. Create a database and run the scripts in order:

   ```sql
   :r sql/01_schema.sql
   :r sql/02_reporting.sql
   ```

2. Set the connection string (user secrets keeps the password out of source control):

   ```bash
   cd src/BuildTrack.Api
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:BuildTrack" "Server=localhost,1433;Database=BuildTrack;User Id=sa;Password=...;TrustServerCertificate=True"
   dotnet run
   ```

## Endpoints

| Method | Path | Description |
|---|---|---|
| GET | `/api/reports/schedule?departmentId=2` | Active projects with % complete, overdue milestones and health status |
| GET | `/api/reports/vendors?fromDate=2025-01-01&toDate=2025-06-30` | Vendor on-time performance for a period |
| GET | `/health` | Liveness check |

## Health rules

| Status | Rule |
|---|---|
| Late | 2+ overdue milestones, or past planned finish with work remaining |
| At risk | 1 overdue milestone, or next milestone due within 3 days |
| On track | Everything else |

## Tests

```bash
dotnet test tests/BuildTrack.Tests
```
