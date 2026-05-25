using GymManagementSystem.Domain.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.Web.ViewModels.Payments;

public class PaymentCreateViewModel
{
    public int MemberId { get; set; }
    public int SubscriptionId { get; set; }
    public decimal Amount { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public string? Description { get; set; }
    public List<SelectListItem> Members { get; set; } = new();
    public List<SelectListItem> Subscriptions { get; set; } = new();
}
