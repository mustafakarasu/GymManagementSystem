using GymManagementSystem.Application.Interfaces.Repositories;
using GymManagementSystem.Domain.Entities;

namespace GymManagementSystem.Tests.Fakes;

public class FakeEquipmentRepository : FakeGenericRepository<Equipment>, IEquipmentRepository
{
}
