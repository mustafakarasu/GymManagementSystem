using GymManagementSystem.Domain.Entities;

namespace GymManagementSystem.Application.Interfaces.Services;

public interface ISubscriptionPlanService
{
    Task<List<SubscriptionPlan>> GetAllAsync();
    Task<SubscriptionPlan?> GetByIdAsync(int id);
    Task<SubscriptionPlan> CreateAsync(string name, string description, decimal price, int durationInDays);
    Task ActivateAsync(int id);
    Task DeactivateAsync(int id);
    Task DeleteAsync(int id);
}
