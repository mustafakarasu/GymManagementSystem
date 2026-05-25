using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.Web.ViewModels.Subscriptions;

public class SubscriptionCreateViewModel
{
    public int MemberId { get; set; }
    public int SubscriptionPlanId { get; set; }
    public DateTime StartDate { get; set; }
    public List<SelectListItem> Members { get; set; } = new();
    public List<SelectListItem> SubscriptionPlans { get; set; } = new();
}
