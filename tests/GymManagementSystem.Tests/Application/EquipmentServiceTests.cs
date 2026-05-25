using GymManagementSystem.Application.Services;
using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Domain.Enums;
using GymManagementSystem.Tests.Fakes;

namespace GymManagementSystem.Tests.Application;

public class EquipmentServiceTests
{
    [Fact]
    public async Task CreateAsync_ShouldCreateActiveEquipment_WhenValuesAreValid()
    {
        var service = new EquipmentService(new FakeEquipmentRepository(), new FakeUnitOfWork());

        var result = await service.CreateAsync("Koşu Bandı", "KB-001", DateTime.Today);

        Assert.Equal(EquipmentStatus.Active, result.Status);
        Assert.Equal("Koşu Bandı", result.Name);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowArgumentException_WhenNameIsEmpty()
    {
        var service = new EquipmentService(new FakeEquipmentRepository(), new FakeUnitOfWork());

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateAsync("", "KB-001", DateTime.Today));
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowArgumentException_WhenSerialNumberIsEmpty()
    {
        var service = new EquipmentService(new FakeEquipmentRepository(), new FakeUnitOfWork());

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateAsync("Koşu Bandı", "", DateTime.Today));
    }

    [Fact]
    public async Task MarkAsInMaintenanceAsync_ShouldSetStatusInMaintenance_WhenEquipmentExists()
    {
        var repository = new FakeEquipmentRepository();
        await repository.AddAsync(new Equipment { Id = 1, Status = EquipmentStatus.Active });
        var service = new EquipmentService(repository, new FakeUnitOfWork());

        await service.MarkAsInMaintenanceAsync(1);
        var equipment = await repository.GetByIdAsync(1);

        Assert.Equal(EquipmentStatus.InMaintenance, equipment!.Status);
    }

    [Fact]
    public async Task MarkAsOutOfServiceAsync_ShouldSetStatusOutOfService_WhenEquipmentExists()
    {
        var repository = new FakeEquipmentRepository();
        await repository.AddAsync(new Equipment { Id = 1, Status = EquipmentStatus.Active });
        var service = new EquipmentService(repository, new FakeUnitOfWork());

        await service.MarkAsOutOfServiceAsync(1);
        var equipment = await repository.GetByIdAsync(1);

        Assert.Equal(EquipmentStatus.OutOfService, equipment!.Status);
    }
}
