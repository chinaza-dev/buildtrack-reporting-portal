namespace BuildTrack.Api;

public enum HealthStatus { OnTrack, AtRisk, Late }

public record ProjectScheduleRow(
    int ProjectId,
    string Code,
    string Name,
    string Department,
    DateTime PlannedFinish,
    int TotalMilestones,
    int CompletedMilestones,
    int OverdueMilestones,
    DateTime? NextDueDate);

public record VendorPerformanceRow(
    int VendorId,
    string Name,
    string Trade,
    int CompletedMilestones,
    int OnTime,
    decimal OnTimePct,
    decimal? AvgDaysLate);

public static class ScheduleHealth
{
    /// <summary>Days before the next milestone at which an otherwise clean project is flagged.</summary>
    public const int WarningWindowDays = 3;

    public static HealthStatus Classify(ProjectScheduleRow row, DateTime asOf)
    {
        var unfinished = row.CompletedMilestones < row.TotalMilestones;

        if (row.OverdueMilestones >= 2 || (unfinished && asOf.Date > row.PlannedFinish.Date))
            return HealthStatus.Late;

        if (row.OverdueMilestones == 1)
            return HealthStatus.AtRisk;

        if (row.NextDueDate is { } next && (next.Date - asOf.Date).TotalDays <= WarningWindowDays)
            return HealthStatus.AtRisk;

        return HealthStatus.OnTrack;
    }

    public static double PercentComplete(ProjectScheduleRow row) =>
        row.TotalMilestones == 0
            ? 0
            : Math.Round(100.0 * row.CompletedMilestones / row.TotalMilestones, 1);
}
