using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Application.Interfaces.Repositories;
using GymManagementSystem.Application.Interfaces.Services;
using GymManagementSystem.Domain.Entities;

namespace GymManagementSystem.Application.Services;

public class SubscriptionPlanService : ISubscriptionPlanService
{
    private readonly ISubscriptionPlanRepository _subscriptionPlanRepository;
    private readonly IUnitOfWork _unitOfWork;

    public SubscriptionPlanService(
        ISubscriptionPlanRepository subscriptionPlanRepository,
        IUnitOfWork unitOfWork)
    {
        _subscriptionPlanRepository = subscriptionPlanRepository;
        _unitOfWork = unitOfWork;
    }

    public Task<List<SubscriptionPlan>> GetAllAsync()
    {
        return _subscriptionPlanRepository.GetAllAsync();
    }

    public Task<SubscriptionPlan?> GetByIdAsync(int id)
    {
        return _subscriptionPlanRepository.GetByIdAsync(id);
    }

    public async Task<SubscriptionPlan> CreateAsync(
        string name,
        string description,
        decimal price,
        int durationInDays)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Paket adı boş olamaz.", nameof(name));
        }

        if (price <= 0)
        {
            throw new ArgumentException("Paket fiyatı sıfırdan büyük olmalıdır.", nameof(price));
        }

        if (durationInDays <= 0)
        {
            throw new ArgumentException("Paket süresi sıfırdan büyük olmalıdır.", nameof(durationInDays));
        }

        var plan = new SubscriptionPlan
        {
            Name = name,
            Description = description,
            Price = price,
            DurationInDays = durationInDays,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _subscriptionPlanRepository.AddAsync(plan);
        await _unitOfWork.SaveChangesAsync();

        return plan;
    }

    public async Task ActivateAsync(int id)
    {
        var plan = await _subscriptionPlanRepository.GetByIdAsync(id);
        if (plan is null)
        {
            throw new InvalidOperationException("Abonelik paketi bulunamadı.");
        }

        plan.Activate();
        plan.UpdatedAt = DateTime.UtcNow;
        _subscriptionPlanRepository.Update(plan);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeactivateAsync(int id)
    {
        var plan = await _subscriptionPlanRepository.GetByIdAsync(id);
        if (plan is null)
        {
            throw new InvalidOperationException("Abonelik paketi bulunamadı.");
        }

        plan.Deactivate();
        plan.UpdatedAt = DateTime.UtcNow;
        _subscriptionPlanRepository.Update(plan);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var plan = await _subscriptionPlanRepository.GetByIdAsync(id);
        if (plan is null)
        {
            throw new InvalidOperationException("Abonelik paketi bulunamadı.");
        }

        plan.UpdatedAt = DateTime.UtcNow;
        _subscriptionPlanRepository.Delete(plan);
        await _unitOfWork.SaveChangesAsync();
    }
}
