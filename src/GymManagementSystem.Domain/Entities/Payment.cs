using GymManagementSystem.Domain.Common;
using GymManagementSystem.Domain.Enums;

namespace GymManagementSystem.Domain.Entities;

public class Payment : BaseEntity
{
    public int MemberId { get; set; }
    public int SubscriptionId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public PaymentStatus Status { get; set; }
    public string? Description { get; set; }

    public void MarkAsPaid()
    {
        Status = PaymentStatus.Paid;
    }

    public void MarkAsCancelled()
    {
        Status = PaymentStatus.Cancelled;
    }
}
