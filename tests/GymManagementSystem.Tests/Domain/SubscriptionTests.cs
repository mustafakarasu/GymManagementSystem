using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Domain.Enums;

namespace GymManagementSystem.Tests.Domain;

public class SubscriptionTests
{
    [Fact]
    public void Activate_ShouldSetStatusActive()
    {
        var subscription = new Subscription { Status = SubscriptionStatus.Cancelled };

        subscription.Activate();

        Assert.Equal(SubscriptionStatus.Active, subscription.Status);
    }

    [Fact]
    public void Cancel_ShouldSetStatusCancelled()
    {
        var subscription = new Subscription { Status = SubscriptionStatus.Active };

        subscription.Cancel();

        Assert.Equal(SubscriptionStatus.Cancelled, subscription.Status);
    }

    [Fact]
    public void Complete_ShouldSetStatusCompleted()
    {
        var subscription = new Subscription { Status = SubscriptionStatus.Active };

        subscription.Complete();

        Assert.Equal(SubscriptionStatus.Completed, subscription.Status);
    }

    [Fact]
    public void IsActiveOn_ShouldReturnTrue_WhenDateIsBetweenStartAndEnd()
    {
        var subscription = new Subscription
        {
            StartDate = new DateTime(2026, 1, 1),
            EndDate = new DateTime(2026, 1, 31),
            Status = SubscriptionStatus.Active
        };

        var result = subscription.IsActiveOn(new DateTime(2026, 1, 15));

        Assert.True(result);
    }

    [Fact]
    public void IsActiveOn_ShouldReturnFalse_WhenDateIsOutsideRange()
    {
        var subscription = new Subscription
        {
            StartDate = new DateTime(2026, 1, 1),
            EndDate = new DateTime(2026, 1, 31),
            Status = SubscriptionStatus.Active
        };

        var result = subscription.IsActiveOn(new DateTime(2026, 2, 1));

        Assert.False(result);
    }
}
