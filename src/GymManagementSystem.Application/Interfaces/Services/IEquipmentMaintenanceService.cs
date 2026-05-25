using GymManagementSystem.Domain.Entities;

namespace GymManagementSystem.Application.Interfaces.Services;

public interface IEquipmentMaintenanceService
{
    Task<List<EquipmentMaintenanceRecord>> GetAllAsync();
    Task<EquipmentMaintenanceRecord?> GetByIdAsync(int id);
    Task<EquipmentMaintenanceRecord> CreateAsync(int equipmentId, DateTime maintenanceDate, string description, decimal cost);
    Task MarkAsCompletedAsync(int id);
    Task MarkAsCancelledAsync(int id);
    Task DeleteAsync(int id);
}
