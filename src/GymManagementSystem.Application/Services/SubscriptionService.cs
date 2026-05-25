using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Application.Interfaces.Repositories;
using GymManagementSystem.Application.Interfaces.Services;
using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Domain.Enums;

namespace GymManagementSystem.Application.Services;

public class SubscriptionService : ISubscriptionService
{
    private readonly ISubscriptionRepository _subscriptionRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly ISubscriptionPlanRepository _subscriptionPlanRepository;
    private readonly IHealthReportService _healthReportService;
    private readonly IUnitOfWork _unitOfWork;

    public SubscriptionService(
        ISubscriptionRepository subscriptionRepository,
        IMemberRepository memberRepository,
        ISubscriptionPlanRepository subscriptionPlanRepository,
        IHealthReportService healthReportService,
        IUnitOfWork unitOfWork)
    {
        _subscriptionRepository = subscriptionRepository;
        _memberRepository = memberRepository;
        _subscriptionPlanRepository = subscriptionPlanRepository;
        _healthReportService = healthReportService;
        _unitOfWork = unitOfWork;
    }

    public Task<List<Subscription>> GetAllAsync()
    {
        return _subscriptionRepository.GetAllAsync();
    }

    public Task<Subscription?> GetByIdAsync(int id)
    {
        return _subscriptionRepository.GetByIdAsync(id);
    }

    public async Task<Subscription> StartSubscriptionAsync(
        int memberId,
        int subscriptionPlanId,
        DateTime startDate)
    {
        var member = await _memberRepository.GetByIdAsync(memberId);
        if (member is null)
        {
            throw new InvalidOperationException("Üye bulunamadı.");
        }

        if (member.Status != MemberStatus.Active)
        {
            throw new InvalidOperationException("Pasif üyeler için abonelik başlatılamaz.");
        }

        var plan = await _subscriptionPlanRepository.GetByIdAsync(subscriptionPlanId);
        if (plan is null)
        {
            throw new InvalidOperationException("Abonelik paketi bulunamadı.");
        }

        if (!plan.IsActive)
        {
            throw new InvalidOperationException("Pasif abonelik paketleri kullanılamaz.");
        }

        var hasValidHealthReport = await _healthReportService.HasValidHealthReportAsync(memberId, startDate);
        if (!hasValidHealthReport)
        {
            throw new InvalidOperationException("Üyenin onaylı ve geçerli sağlık raporu bulunmamaktadır.");
        }

        var subscription = new Subscription
        {
            MemberId = memberId,
            SubscriptionPlanId = subscriptionPlanId,
            StartDate = startDate,
            EndDate = startDate.AddDays(plan.DurationInDays),
            Status = SubscriptionStatus.Active,
            CreatedAt = DateTime.UtcNow
        };

        await _subscriptionRepository.AddAsync(subscription);
        await _unitOfWork.SaveChangesAsync();

        return subscription;
    }

    public async Task CancelAsync(int id)
    {
        var subscription = await GetRequiredSubscriptionAsync(id);
        subscription.Cancel();
        subscription.UpdatedAt = DateTime.UtcNow;
        _subscriptionRepository.Update(subscription);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task CompleteAsync(int id)
    {
        var subscription = await GetRequiredSubscriptionAsync(id);
        subscription.Complete();
        subscription.UpdatedAt = DateTime.UtcNow;
        _subscriptionRepository.Update(subscription);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var subscription = await GetRequiredSubscriptionAsync(id);
        subscription.UpdatedAt = DateTime.UtcNow;
        _subscriptionRepository.Delete(subscription);
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<Subscription> GetRequiredSubscriptionAsync(int id)
    {
        var subscription = await _subscriptionRepository.GetByIdAsync(id);
        if (subscription is null)
        {
            throw new InvalidOperationException("Abonelik bulunamadı.");
        }

        return subscription;
    }
}
