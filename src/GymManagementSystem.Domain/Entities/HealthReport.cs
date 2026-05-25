using GymManagementSystem.Domain.Common;
using GymManagementSystem.Domain.Enums;

namespace GymManagementSystem.Domain.Entities;

public class HealthReport : BaseEntity
{
    public int MemberId { get; set; }
    public DateTime ReportDate { get; set; }
    public DateTime ExpireDate { get; set; }
    public HealthReportStatus Status { get; set; }
    public string? Description { get; set; }

    public bool IsValidOn(DateTime date)
    {
        return Status == HealthReportStatus.Approved &&
               ReportDate.Date <= date.Date &&
               ExpireDate.Date >= date.Date;
    }

    public void Approve()
    {
        Status = HealthReportStatus.Approved;
    }

    public void Reject()
    {
        Status = HealthReportStatus.Rejected;
    }

    public void Expire()
    {
        Status = HealthReportStatus.Expired;
    }
}
