using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Domain.Enums;

namespace GymManagementSystem.Tests.Domain;

public class EquipmentMaintenanceRecordTests
{
    [Fact]
    public void MarkAsCompleted_ShouldSetStatusCompleted()
    {
        var record = new EquipmentMaintenanceRecord { Status = MaintenanceStatus.Planned };

        record.MarkAsCompleted();

        Assert.Equal(MaintenanceStatus.Completed, record.Status);
    }

    [Fact]
    public void MarkAsCancelled_ShouldSetStatusCancelled()
    {
        var record = new EquipmentMaintenanceRecord { Status = MaintenanceStatus.Planned };

        record.MarkAsCancelled();

        Assert.Equal(MaintenanceStatus.Cancelled, record.Status);
    }
}
