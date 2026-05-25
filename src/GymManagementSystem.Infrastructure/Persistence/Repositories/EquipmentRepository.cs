using GymManagementSystem.Application.Interfaces.Repositories;
using GymManagementSystem.Domain.Entities;

namespace GymManagementSystem.Infrastructure.Persistence.Repositories;

public class EquipmentRepository : GenericRepository<Equipment>, IEquipmentRepository
{
    public EquipmentRepository(GymDbContext context) : base(context)
    {
    }
}
