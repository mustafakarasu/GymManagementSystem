using GymManagementSystem.Application.Services;
using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Tests.Fakes;

namespace GymManagementSystem.Tests.Application;

public class SubscriptionPlanServiceTests
{
    [Fact]
    public async Task CreateAsync_ShouldCreateActivePlan_WhenValuesAreValid()
    {
        var service = new SubscriptionPlanService(new FakeSubscriptionPlanRepository(), new FakeUnitOfWork());

        var result = await service.CreateAsync("Aylık Paket", "30 günlük paket", 750, 30);

        Assert.True(result.IsActive);
        Assert.Equal(750, result.Price);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task CreateAsync_ShouldThrowArgumentException_WhenPriceIsZeroOrNegative(decimal price)
    {
        var service = new SubscriptionPlanService(new FakeSubscriptionPlanRepository(), new FakeUnitOfWork());

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateAsync("Aylık Paket", "30 günlük paket", price, 30));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task CreateAsync_ShouldThrowArgumentException_WhenDurationIsZeroOrNegative(int duration)
    {
        var service = new SubscriptionPlanService(new FakeSubscriptionPlanRepository(), new FakeUnitOfWork());

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateAsync("Aylık Paket", "30 günlük paket", 750, duration));
    }

    [Fact]
    public async Task DeactivateAsync_ShouldSetPlanInactive_WhenPlanExists()
    {
        var repository = new FakeSubscriptionPlanRepository();
        await repository.AddAsync(new SubscriptionPlan { Id = 1, IsActive = true });
        var service = new SubscriptionPlanService(repository, new FakeUnitOfWork());

        await service.DeactivateAsync(1);
        var plan = await repository.GetByIdAsync(1);

        Assert.False(plan!.IsActive);
    }
}
