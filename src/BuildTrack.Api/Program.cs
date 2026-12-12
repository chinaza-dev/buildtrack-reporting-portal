using System.Data;
using BuildTrack.Api;
using Dapper;
using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("BuildTrack")
    ?? throw new InvalidOperationException("Missing connection string 'BuildTrack'.");

builder.Services.AddScoped<IDbConnection>(_ => new SqlConnection(connectionString));

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapGet("/api/reports/schedule", async (IDbConnection db, int? departmentId) =>
{
    var asOf = DateTime.Today;
    var rows = await db.QueryAsync<ProjectScheduleRow>(
        "dbo.usp_ProjectScheduleReport",
        new { DepartmentId = departmentId, AsOf = asOf },
        commandType: CommandType.StoredProcedure);

    return rows.Select(r => new
    {
        r.Code,
        r.Name,
        r.Department,
        r.PlannedFinish,
        PercentComplete = ScheduleHealth.PercentComplete(r),
        r.OverdueMilestones,
        r.NextDueDate,
        Health = ScheduleHealth.Classify(r, asOf).ToString()
    });
});

app.MapGet("/api/reports/vendors", async (IDbConnection db, DateTime fromDate, DateTime toDate) =>
{
    if (toDate < fromDate)
        return Results.BadRequest(new { error = "toDate must be on or after fromDate" });

    var rows = await db.QueryAsync<VendorPerformanceRow>(
        "dbo.usp_VendorPerformance",
        new { From = fromDate.Date, To = toDate.Date },
        commandType: CommandType.StoredProcedure);

    return Results.Ok(rows);
});

app.Run();

public partial class Program { }
