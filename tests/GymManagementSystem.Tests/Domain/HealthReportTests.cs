using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Domain.Enums;

namespace GymManagementSystem.Tests.Domain;

public class HealthReportTests
{
    [Fact]
    public void Approve_ShouldSetStatusApproved()
    {
        var report = new HealthReport { Status = HealthReportStatus.Waiting };

        report.Approve();

        Assert.Equal(HealthReportStatus.Approved, report.Status);
    }

    [Fact]
    public void Reject_ShouldSetStatusRejected()
    {
        var report = new HealthReport { Status = HealthReportStatus.Waiting };

        report.Reject();

        Assert.Equal(HealthReportStatus.Rejected, report.Status);
    }

    [Fact]
    public void Expire_ShouldSetStatusExpired()
    {
        var report = new HealthReport { Status = HealthReportStatus.Approved };

        report.Expire();

        Assert.Equal(HealthReportStatus.Expired, report.Status);
    }

    [Fact]
    public void IsValidOn_ShouldReturnTrue_WhenApprovedAndDateIsValid()
    {
        var report = new HealthReport
        {
            ReportDate = new DateTime(2026, 1, 1),
            ExpireDate = new DateTime(2026, 12, 31),
            Status = HealthReportStatus.Approved
        };

        var result = report.IsValidOn(new DateTime(2026, 5, 1));

        Assert.True(result);
    }

    [Fact]
    public void IsValidOn_ShouldReturnFalse_WhenReportExpired()
    {
        var report = new HealthReport
        {
            ReportDate = new DateTime(2026, 1, 1),
            ExpireDate = new DateTime(2026, 1, 31),
            Status = HealthReportStatus.Approved
        };

        var result = report.IsValidOn(new DateTime(2026, 2, 1));

        Assert.False(result);
    }
}
