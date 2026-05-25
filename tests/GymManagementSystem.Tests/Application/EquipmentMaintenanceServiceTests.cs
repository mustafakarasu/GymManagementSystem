using GymManagementSystem.Application.Services;
using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Domain.Enums;
using GymManagementSystem.Tests.Fakes;

namespace GymManagementSystem.Tests.Application;

public class EquipmentMaintenanceServiceTests
{
    [Fact]
    public async Task CreateAsync_ShouldCreatePlannedMaintenanceRecord_WhenValuesAreValid()
    {
        var equipmentRepository = new FakeEquipmentRepository();
        await equipmentRepository.AddAsync(new Equipment { Id = 1 });
        var service = new EquipmentMaintenanceService(
            new FakeEquipmentMaintenanceRecordRepository(),
            equipmentRepository,
            new FakeUnitOfWork());

        var result = await service.CreateAsync(1, DateTime.Today, "İlk bakım", 250);

        Assert.Equal(MaintenanceStatus.Planned, result.Status);
        Assert.Equal(250, result.Cost);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowInvalidOperationException_WhenEquipmentDoesNotExist()
    {
        var service = new EquipmentMaintenanceService(
            new FakeEquipmentMaintenanceRecordRepository(),
            new FakeEquipmentRepository(),
            new FakeUnitOfWork());

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateAsync(1, DateTime.Today, "İlk bakım", 250));
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowArgumentException_WhenDescriptionIsEmpty()
    {
        var equipmentRepository = new FakeEquipmentRepository();
        await equipmentRepository.AddAsync(new Equipment { Id = 1 });
        var service = new EquipmentMaintenanceService(
            new FakeEquipmentMaintenanceRecordRepository(),
            equipmentRepository,
            new FakeUnitOfWork());

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateAsync(1, DateTime.Today, "", 250));
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowArgumentException_WhenCostIsNegative()
    {
        var equipmentRepository = new FakeEquipmentRepository();
        await equipmentRepository.AddAsync(new Equipment { Id = 1 });
        var service = new EquipmentMaintenanceService(
            new FakeEquipmentMaintenanceRecordRepository(),
            equipmentRepository,
            new FakeUnitOfWork());

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateAsync(1, DateTime.Today, "İlk bakım", -1));
    }

    [Fact]
    public async Task MarkAsCompletedAsync_ShouldSetStatusCompleted_WhenRecordExists()
    {
        var repository = new FakeEquipmentMaintenanceRecordRepository();
        await repository.AddAsync(new EquipmentMaintenanceRecord { Id = 1, Status = MaintenanceStatus.Planned });
        var service = new EquipmentMaintenanceService(repository, new FakeEquipmentRepository(), new FakeUnitOfWork());

        await service.MarkAsCompletedAsync(1);
        var record = await repository.GetByIdAsync(1);

        Assert.Equal(MaintenanceStatus.Completed, record!.Status);
    }

    [Fact]
    public async Task MarkAsCancelledAsync_ShouldSetStatusCancelled_WhenRecordExists()
    {
        var repository = new FakeEquipmentMaintenanceRecordRepository();
        await repository.AddAsync(new EquipmentMaintenanceRecord { Id = 1, Status = MaintenanceStatus.Planned });
        var service = new EquipmentMaintenanceService(repository, new FakeEquipmentRepository(), new FakeUnitOfWork());

        await service.MarkAsCancelledAsync(1);
        var record = await repository.GetByIdAsync(1);

        Assert.Equal(MaintenanceStatus.Cancelled, record!.Status);
    }
}
