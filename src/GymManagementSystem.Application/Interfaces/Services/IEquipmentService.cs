using GymManagementSystem.Domain.Entities;

namespace GymManagementSystem.Application.Interfaces.Services;

public interface IEquipmentService
{
    Task<List<Equipment>> GetAllAsync();
    Task<Equipment?> GetByIdAsync(int id);
    Task<Equipment> CreateAsync(string name, string serialNumber, DateTime purchaseDate);
    Task MarkAsActiveAsync(int id);
    Task MarkAsInMaintenanceAsync(int id);
    Task MarkAsOutOfServiceAsync(int id);
    Task DeleteAsync(int id);
}
