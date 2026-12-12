using BuildTrack.Api;
using Xunit;

namespace BuildTrack.Tests;

public class ScheduleHealthTests
{
    private static readonly DateTime AsOf = new(2025, 6, 10);

    private static ProjectScheduleRow Row(
        int total = 10, int done = 4, int overdue = 0,
        DateTime? finish = null, DateTime? nextDue = null) =>
        new(1, "OTT-RIV-014", "Riverside Townhomes", "Construction",
            finish ?? AsOf.AddMonths(3), total, done, overdue, nextDue ?? AsOf.AddDays(14));

    [Fact]
    public void CleanProject_IsOnTrack() =>
        Assert.Equal(HealthStatus.OnTrack, ScheduleHealth.Classify(Row(), AsOf));

    [Fact]
    public void OneOverdueMilestone_IsAtRisk() =>
        Assert.Equal(HealthStatus.AtRisk, ScheduleHealth.Classify(Row(overdue: 1), AsOf));

    [Fact]
    public void MilestoneDueWithinWarningWindow_IsAtRisk() =>
        Assert.Equal(HealthStatus.AtRisk, ScheduleHealth.Classify(Row(nextDue: AsOf.AddDays(2)), AsOf));

    [Fact]
    public void TwoOverdueMilestones_IsLate() =>
        Assert.Equal(HealthStatus.Late, ScheduleHealth.Classify(Row(overdue: 2), AsOf));

    [Fact]
    public void PastPlannedFinishWithWorkRemaining_IsLate() =>
        Assert.Equal(HealthStatus.Late, ScheduleHealth.Classify(Row(finish: AsOf.AddDays(-1)), AsOf));

    [Theory]
    [InlineData(0, 0, 0.0)]
    [InlineData(8, 3, 37.5)]
    [InlineData(3, 1, 33.3)]
    public void PercentComplete_IsRoundedToOneDecimal(int total, int done, double expected) =>
        Assert.Equal(expected, ScheduleHealth.PercentComplete(Row(total, done)));
}
