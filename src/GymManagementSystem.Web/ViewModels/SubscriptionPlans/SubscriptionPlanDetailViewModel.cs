namespace GymManagementSystem.Web.ViewModels.SubscriptionPlans;

public class SubscriptionPlanDetailViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int DurationInDays { get; set; }
    public string IsActiveText { get; set; } = string.Empty;
}
