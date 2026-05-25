using GymManagementSystem.Application.Interfaces.Repositories;
using GymManagementSystem.Domain.Entities;

namespace GymManagementSystem.Tests.Fakes;

public class FakeHealthReportRepository : FakeGenericRepository<HealthReport>, IHealthReportRepository
{
}
