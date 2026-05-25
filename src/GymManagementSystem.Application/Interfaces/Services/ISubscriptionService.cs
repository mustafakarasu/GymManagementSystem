using GymManagementSystem.Domain.Entities;

namespace GymManagementSystem.Application.Interfaces.Services;

public interface ISubscriptionService
{
    Task<List<Subscription>> GetAllAsync();
    Task<Subscription?> GetByIdAsync(int id);
    Task<Subscription> StartSubscriptionAsync(int memberId, int subscriptionPlanId, DateTime startDate);
    Task CancelAsync(int id);
    Task CompleteAsync(int id);
    Task DeleteAsync(int id);
}
