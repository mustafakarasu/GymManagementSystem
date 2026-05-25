using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Application.Interfaces.Repositories;
using GymManagementSystem.Application.Interfaces.Services;
using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Domain.Enums;

namespace GymManagementSystem.Application.Services;

public class EquipmentMaintenanceService : IEquipmentMaintenanceService
{
    private readonly IEquipmentMaintenanceRecordRepository _maintenanceRecordRepository;
    private readonly IEquipmentRepository _equipmentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public EquipmentMaintenanceService(
        IEquipmentMaintenanceRecordRepository maintenanceRecordRepository,
        IEquipmentRepository equipmentRepository,
        IUnitOfWork unitOfWork)
    {
        _maintenanceRecordRepository = maintenanceRecordRepository;
        _equipmentRepository = equipmentRepository;
        _unitOfWork = unitOfWork;
    }

    public Task<List<EquipmentMaintenanceRecord>> GetAllAsync()
    {
        return _maintenanceRecordRepository.GetAllAsync();
    }

    public Task<EquipmentMaintenanceRecord?> GetByIdAsync(int id)
    {
        return _maintenanceRecordRepository.GetByIdAsync(id);
    }

    public async Task<EquipmentMaintenanceRecord> CreateAsync(
        int equipmentId,
        DateTime maintenanceDate,
        string description,
        decimal cost)
    {
        if (!await _equipmentRepository.ExistsAsync(equipmentId))
        {
            throw new InvalidOperationException("Spor aleti bulunamadı.");
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Açıklama boş olamaz.", nameof(description));
        }

        if (cost < 0)
        {
            throw new ArgumentException("Bakım/tamir maliyeti negatif olamaz.", nameof(cost));
        }

        var record = new EquipmentMaintenanceRecord
        {
            EquipmentId = equipmentId,
            MaintenanceDate = maintenanceDate,
            Description = description,
            Cost = cost,
            Status = MaintenanceStatus.Planned,
            CreatedAt = DateTime.UtcNow
        };

        await _maintenanceRecordRepository.AddAsync(record);
        await _unitOfWork.SaveChangesAsync();

        return record;
    }

    public async Task MarkAsCompletedAsync(int id)
    {
        var record = await GetRequiredRecordAsync(id);
        record.MarkAsCompleted();
        record.UpdatedAt = DateTime.UtcNow;
        _maintenanceRecordRepository.Update(record);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task MarkAsCancelledAsync(int id)
    {
        var record = await GetRequiredRecordAsync(id);
        record.MarkAsCancelled();
        record.UpdatedAt = DateTime.UtcNow;
        _maintenanceRecordRepository.Update(record);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var record = await GetRequiredRecordAsync(id);
        record.UpdatedAt = DateTime.UtcNow;
        _maintenanceRecordRepository.Delete(record);
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<EquipmentMaintenanceRecord> GetRequiredRecordAsync(int id)
    {
        var record = await _maintenanceRecordRepository.GetByIdAsync(id);
        if (record is null)
        {
            throw new InvalidOperationException("Bakım/tamir kaydı bulunamadı.");
        }

        return record;
    }
}
