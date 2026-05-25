using GymManagementSystem.Application.Interfaces.Repositories;
using GymManagementSystem.Domain.Entities;

namespace GymManagementSystem.Infrastructure.Persistence.Repositories;

public class HealthReportRepository : GenericRepository<HealthReport>, IHealthReportRepository
{
    public HealthReportRepository(GymDbContext context) : base(context)
    {
    }
}
