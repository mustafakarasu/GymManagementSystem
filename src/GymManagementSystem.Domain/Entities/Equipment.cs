using GymManagementSystem.Domain.Common;
using GymManagementSystem.Domain.Enums;

namespace GymManagementSystem.Domain.Entities;

public class Equipment : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public DateTime PurchaseDate { get; set; }
    public EquipmentStatus Status { get; set; }

    public void MarkAsActive()
    {
        Status = EquipmentStatus.Active;
    }

    public void MarkAsInMaintenance()
    {
        Status = EquipmentStatus.InMaintenance;
    }

    public void MarkAsOutOfService()
    {
        Status = EquipmentStatus.OutOfService;
    }
}
