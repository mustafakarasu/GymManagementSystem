using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Application.Interfaces.Repositories;
using GymManagementSystem.Application.Interfaces.Services;
using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Domain.Enums;

namespace GymManagementSystem.Application.Services;

public class EquipmentService : IEquipmentService
{
    private readonly IEquipmentRepository _equipmentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public EquipmentService(IEquipmentRepository equipmentRepository, IUnitOfWork unitOfWork)
    {
        _equipmentRepository = equipmentRepository;
        _unitOfWork = unitOfWork;
    }

    public Task<List<Equipment>> GetAllAsync()
    {
        return _equipmentRepository.GetAllAsync();
    }

    public Task<Equipment?> GetByIdAsync(int id)
    {
        return _equipmentRepository.GetByIdAsync(id);
    }

    public async Task<Equipment> CreateAsync(string name, string serialNumber, DateTime purchaseDate)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Spor aleti adı boş olamaz.", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(serialNumber))
        {
            throw new ArgumentException("Seri numarası boş olamaz.", nameof(serialNumber));
        }

        var equipment = new Equipment
        {
            Name = name,
            SerialNumber = serialNumber,
            PurchaseDate = purchaseDate,
            Status = EquipmentStatus.Active,
            CreatedAt = DateTime.UtcNow
        };

        await _equipmentRepository.AddAsync(equipment);
        await _unitOfWork.SaveChangesAsync();

        return equipment;
    }

    public async Task MarkAsActiveAsync(int id)
    {
        var equipment = await GetRequiredEquipmentAsync(id);
        equipment.MarkAsActive();
        equipment.UpdatedAt = DateTime.UtcNow;
        _equipmentRepository.Update(equipment);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task MarkAsInMaintenanceAsync(int id)
    {
        var equipment = await GetRequiredEquipmentAsync(id);
        equipment.MarkAsInMaintenance();
        equipment.UpdatedAt = DateTime.UtcNow;
        _equipmentRepository.Update(equipment);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task MarkAsOutOfServiceAsync(int id)
    {
        var equipment = await GetRequiredEquipmentAsync(id);
        equipment.MarkAsOutOfService();
        equipment.UpdatedAt = DateTime.UtcNow;
        _equipmentRepository.Update(equipment);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var equipment = await GetRequiredEquipmentAsync(id);
        equipment.UpdatedAt = DateTime.UtcNow;
        _equipmentRepository.Delete(equipment);
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<Equipment> GetRequiredEquipmentAsync(int id)
    {
        var equipment = await _equipmentRepository.GetByIdAsync(id);
        if (equipment is null)
        {
            throw new InvalidOperationException("Spor aleti bulunamadı.");
        }

        return equipment;
    }
}
