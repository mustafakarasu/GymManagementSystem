using GymManagementSystem.Domain.Entities;

namespace GymManagementSystem.Tests.Domain;

public class SubscriptionPlanTests
{
    [Fact]
    public void Activate_ShouldSetIsActiveTrue()
    {
        var plan = new SubscriptionPlan { IsActive = false };

        plan.Activate();

        Assert.True(plan.IsActive);
    }

    [Fact]
    public void Deactivate_ShouldSetIsActiveFalse()
    {
        var plan = new SubscriptionPlan { IsActive = true };

        plan.Deactivate();

        Assert.False(plan.IsActive);
    }
}
