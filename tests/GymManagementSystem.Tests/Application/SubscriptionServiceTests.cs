using GymManagementSystem.Application.Services;
using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Domain.Enums;
using GymManagementSystem.Tests.Fakes;

namespace GymManagementSystem.Tests.Application;

public class SubscriptionServiceTests
{
    [Fact]
    public async Task StartSubscriptionAsync_ShouldCreateActiveSubscription_WhenMemberPlanAndHealthReportAreValid()
    {
        var memberRepository = new FakeMemberRepository();
        var planRepository = new FakeSubscriptionPlanRepository();
        var healthReportRepository = new FakeHealthReportRepository();
        await memberRepository.AddAsync(new Member { Id = 1, Status = MemberStatus.Active });
        await planRepository.AddAsync(new SubscriptionPlan { Id = 1, IsActive = true, DurationInDays = 30 });
        await healthReportRepository.AddAsync(new HealthReport
        {
            Id = 1,
            MemberId = 1,
            ReportDate = DateTime.Today.AddDays(-1),
            ExpireDate = DateTime.Today.AddYears(1),
            Status = HealthReportStatus.Approved
        });
        var healthService = new HealthReportService(healthReportRepository, memberRepository, new FakeUnitOfWork());
        var service = new SubscriptionService(
            new FakeSubscriptionRepository(),
            memberRepository,
            planRepository,
            healthService,
            new FakeUnitOfWork());

        var result = await service.StartSubscriptionAsync(1, 1, DateTime.Today);

        Assert.Equal(SubscriptionStatus.Active, result.Status);
        Assert.Equal(DateTime.Today.AddDays(30), result.EndDate);
    }

    [Fact]
    public async Task StartSubscriptionAsync_ShouldThrowInvalidOperationException_WhenMemberDoesNotExist()
    {
        var service = CreateService(new FakeMemberRepository(), new FakeSubscriptionPlanRepository(), new FakeHealthReportRepository());

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.StartSubscriptionAsync(1, 1, DateTime.Today));
    }

    [Fact]
    public async Task StartSubscriptionAsync_ShouldThrowInvalidOperationException_WhenMemberIsPassive()
    {
        var memberRepository = new FakeMemberRepository();
        await memberRepository.AddAsync(new Member { Id = 1, Status = MemberStatus.Passive });
        var service = CreateService(memberRepository, new FakeSubscriptionPlanRepository(), new FakeHealthReportRepository());

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.StartSubscriptionAsync(1, 1, DateTime.Today));
    }

    [Fact]
    public async Task StartSubscriptionAsync_ShouldThrowInvalidOperationException_WhenPlanDoesNotExist()
    {
        var memberRepository = new FakeMemberRepository();
        await memberRepository.AddAsync(new Member { Id = 1, Status = MemberStatus.Active });
        var service = CreateService(memberRepository, new FakeSubscriptionPlanRepository(), new FakeHealthReportRepository());

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.StartSubscriptionAsync(1, 1, DateTime.Today));
    }

    [Fact]
    public async Task StartSubscriptionAsync_ShouldThrowInvalidOperationException_WhenPlanIsInactive()
    {
        var memberRepository = new FakeMemberRepository();
        var planRepository = new FakeSubscriptionPlanRepository();
        await memberRepository.AddAsync(new Member { Id = 1, Status = MemberStatus.Active });
        await planRepository.AddAsync(new SubscriptionPlan { Id = 1, IsActive = false, DurationInDays = 30 });
        var service = CreateService(memberRepository, planRepository, new FakeHealthReportRepository());

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.StartSubscriptionAsync(1, 1, DateTime.Today));
    }

    [Fact]
    public async Task StartSubscriptionAsync_ShouldThrowInvalidOperationException_WhenHealthReportIsMissing()
    {
        var memberRepository = new FakeMemberRepository();
        var planRepository = new FakeSubscriptionPlanRepository();
        await memberRepository.AddAsync(new Member { Id = 1, Status = MemberStatus.Active });
        await planRepository.AddAsync(new SubscriptionPlan { Id = 1, IsActive = true, DurationInDays = 30 });
        var service = CreateService(memberRepository, planRepository, new FakeHealthReportRepository());

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.StartSubscriptionAsync(1, 1, DateTime.Today));
    }

    [Fact]
    public async Task CancelAsync_ShouldSetStatusCancelled_WhenSubscriptionExists()
    {
        var repository = new FakeSubscriptionRepository();
        await repository.AddAsync(new Subscription { Id = 1, Status = SubscriptionStatus.Active });
        var service = CreateService(new FakeMemberRepository(), new FakeSubscriptionPlanRepository(), new FakeHealthReportRepository(), repository);

        await service.CancelAsync(1);
        var subscription = await repository.GetByIdAsync(1);

        Assert.Equal(SubscriptionStatus.Cancelled, subscription!.Status);
    }

    [Fact]
    public async Task CompleteAsync_ShouldSetStatusCompleted_WhenSubscriptionExists()
    {
        var repository = new FakeSubscriptionRepository();
        await repository.AddAsync(new Subscription { Id = 1, Status = SubscriptionStatus.Active });
        var service = CreateService(new FakeMemberRepository(), new FakeSubscriptionPlanRepository(), new FakeHealthReportRepository(), repository);

        await service.CompleteAsync(1);
        var subscription = await repository.GetByIdAsync(1);

        Assert.Equal(SubscriptionStatus.Completed, subscription!.Status);
    }

    private static SubscriptionService CreateService(
        FakeMemberRepository memberRepository,
        FakeSubscriptionPlanRepository planRepository,
        FakeHealthReportRepository healthReportRepository,
        FakeSubscriptionRepository? subscriptionRepository = null)
    {
        var healthService = new HealthReportService(healthReportRepository, memberRepository, new FakeUnitOfWork());

        return new SubscriptionService(
            subscriptionRepository ?? new FakeSubscriptionRepository(),
            memberRepository,
            planRepository,
            healthService,
            new FakeUnitOfWork());
    }
}
