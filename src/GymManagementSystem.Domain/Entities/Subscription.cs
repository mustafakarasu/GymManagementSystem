using GymManagementSystem.Domain.Common;
using GymManagementSystem.Domain.Enums;

namespace GymManagementSystem.Domain.Entities;

public class Subscription : BaseEntity
{
    public int MemberId { get; set; }
    public int SubscriptionPlanId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public SubscriptionStatus Status { get; set; }

    public void Activate()
    {
        Status = SubscriptionStatus.Active;
    }

    public void Cancel()
    {
        Status = SubscriptionStatus.Cancelled;
    }

    public void Complete()
    {
        Status = SubscriptionStatus.Completed;
    }

    public bool IsActiveOn(DateTime date)
    {
        return Status == SubscriptionStatus.Active &&
               StartDate.Date <= date.Date &&
               EndDate.Date >= date.Date;
    }
}
