using GymManagementSystem.Application.Interfaces.Repositories;
using GymManagementSystem.Domain.Entities;

namespace GymManagementSystem.Infrastructure.Persistence.Repositories;

public class SubscriptionPlanRepository : GenericRepository<SubscriptionPlan>, ISubscriptionPlanRepository
{
    public SubscriptionPlanRepository(GymDbContext context) : base(context)
    {
    }
}
