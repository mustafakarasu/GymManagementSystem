using GymManagementSystem.Application.Services;
using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Domain.Enums;
using GymManagementSystem.Tests.Fakes;

namespace GymManagementSystem.Tests.Application;

public class PaymentServiceTests
{
    [Fact]
    public async Task CreateAsync_ShouldCreatePendingPayment_WhenValuesAreValid()
    {
        var memberRepository = new FakeMemberRepository();
        var subscriptionRepository = new FakeSubscriptionRepository();
        await memberRepository.AddAsync(new Member { Id = 1 });
        await subscriptionRepository.AddAsync(new Subscription { Id = 1 });
        var service = new PaymentService(new FakePaymentRepository(), memberRepository, subscriptionRepository, new FakeUnitOfWork());

        var result = await service.CreateAsync(1, 1, 750, PaymentMethod.Cash, "İlk ödeme");

        Assert.Equal(PaymentStatus.Pending, result.Status);
        Assert.Equal(750, result.Amount);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowInvalidOperationException_WhenMemberDoesNotExist()
    {
        var service = new PaymentService(
            new FakePaymentRepository(),
            new FakeMemberRepository(),
            new FakeSubscriptionRepository(),
            new FakeUnitOfWork());

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateAsync(1, 1, 750, PaymentMethod.Cash, null));
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowInvalidOperationException_WhenSubscriptionDoesNotExist()
    {
        var memberRepository = new FakeMemberRepository();
        await memberRepository.AddAsync(new Member { Id = 1 });
        var service = new PaymentService(new FakePaymentRepository(), memberRepository, new FakeSubscriptionRepository(), new FakeUnitOfWork());

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateAsync(1, 1, 750, PaymentMethod.Cash, null));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task CreateAsync_ShouldThrowArgumentException_WhenAmountIsZeroOrNegative(decimal amount)
    {
        var memberRepository = new FakeMemberRepository();
        var subscriptionRepository = new FakeSubscriptionRepository();
        await memberRepository.AddAsync(new Member { Id = 1 });
        await subscriptionRepository.AddAsync(new Subscription { Id = 1 });
        var service = new PaymentService(new FakePaymentRepository(), memberRepository, subscriptionRepository, new FakeUnitOfWork());

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateAsync(1, 1, amount, PaymentMethod.Cash, null));
    }

    [Fact]
    public async Task MarkAsPaidAsync_ShouldSetStatusPaid_WhenPaymentExists()
    {
        var repository = new FakePaymentRepository();
        await repository.AddAsync(new Payment { Id = 1, Status = PaymentStatus.Pending });
        var service = new PaymentService(repository, new FakeMemberRepository(), new FakeSubscriptionRepository(), new FakeUnitOfWork());

        await service.MarkAsPaidAsync(1);
        var payment = await repository.GetByIdAsync(1);

        Assert.Equal(PaymentStatus.Paid, payment!.Status);
    }

    [Fact]
    public async Task MarkAsCancelledAsync_ShouldSetStatusCancelled_WhenPaymentExists()
    {
        var repository = new FakePaymentRepository();
        await repository.AddAsync(new Payment { Id = 1, Status = PaymentStatus.Pending });
        var service = new PaymentService(repository, new FakeMemberRepository(), new FakeSubscriptionRepository(), new FakeUnitOfWork());

        await service.MarkAsCancelledAsync(1);
        var payment = await repository.GetByIdAsync(1);

        Assert.Equal(PaymentStatus.Cancelled, payment!.Status);
    }
}
