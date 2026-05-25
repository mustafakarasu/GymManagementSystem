namespace GymManagementSystem.Web.ViewModels.Payments;

public class PaymentDetailViewModel
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public int SubscriptionId { get; set; }
    public string SubscriptionText { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public string PaymentMethodText { get; set; } = string.Empty;
    public string StatusText { get; set; } = string.Empty;
    public string? Description { get; set; }
}
