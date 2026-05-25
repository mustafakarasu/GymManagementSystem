using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Domain.Enums;

namespace GymManagementSystem.Tests.Domain;

public class EquipmentTests
{
    [Fact]
    public void MarkAsActive_ShouldSetStatusActive()
    {
        var equipment = new Equipment { Status = EquipmentStatus.InMaintenance };

        equipment.MarkAsActive();

        Assert.Equal(EquipmentStatus.Active, equipment.Status);
    }

    [Fact]
    public void MarkAsInMaintenance_ShouldSetStatusInMaintenance()
    {
        var equipment = new Equipment { Status = EquipmentStatus.Active };

        equipment.MarkAsInMaintenance();

        Assert.Equal(EquipmentStatus.InMaintenance, equipment.Status);
    }

    [Fact]
    public void MarkAsOutOfService_ShouldSetStatusOutOfService()
    {
        var equipment = new Equipment { Status = EquipmentStatus.Active };

        equipment.MarkAsOutOfService();

        Assert.Equal(EquipmentStatus.OutOfService, equipment.Status);
    }
}
