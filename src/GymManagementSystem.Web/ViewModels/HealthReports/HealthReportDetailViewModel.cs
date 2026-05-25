namespace GymManagementSystem.Web.ViewModels.HealthReports;

public class HealthReportDetailViewModel
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public DateTime ReportDate { get; set; }
    public DateTime ExpireDate { get; set; }
    public string StatusText { get; set; } = string.Empty;
    public string? Description { get; set; }
}
