using GymManagementSystem.Domain.Common;
using GymManagementSystem.Domain.Enums;

namespace GymManagementSystem.Domain.Entities;

public class EquipmentMaintenanceRecord : BaseEntity
{
    public int EquipmentId { get; set; }
    public DateTime MaintenanceDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Cost { get; set; }
    public MaintenanceStatus Status { get; set; }

    public void MarkAsCompleted()
    {
        Status = MaintenanceStatus.Completed;
    }

    public void MarkAsCancelled()
    {
        Status = MaintenanceStatus.Cancelled;
    }
}
