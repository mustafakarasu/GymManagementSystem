using GymManagementSystem.Application.Interfaces.Repositories;
using GymManagementSystem.Domain.Entities;

namespace GymManagementSystem.Infrastructure.Persistence.Repositories;

public class EquipmentMaintenanceRecordRepository
    : GenericRepository<EquipmentMaintenanceRecord>, IEquipmentMaintenanceRecordRepository
{
    public EquipmentMaintenanceRecordRepository(GymDbContext context) : base(context)
    {
    }
}
