using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.Web.ViewModels.HealthReports;

public class HealthReportCreateViewModel
{
    public int MemberId { get; set; }
    public DateTime ReportDate { get; set; }
    public DateTime ExpireDate { get; set; }
    public string? Description { get; set; }
    public List<SelectListItem> Members { get; set; } = new();
}
