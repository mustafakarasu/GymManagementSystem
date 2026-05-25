using GymManagementSystem.Domain.Entities;

namespace GymManagementSystem.Application.Interfaces.Services;

public interface IHealthReportService
{
    Task<List<HealthReport>> GetAllAsync();
    Task<HealthReport?> GetByIdAsync(int id);
    Task<HealthReport> CreateAsync(int memberId, DateTime reportDate, DateTime expireDate, string? description);
    Task ApproveAsync(int id);
    Task RejectAsync(int id);
    Task ExpireAsync(int id);
    Task<bool> HasValidHealthReportAsync(int memberId, DateTime date);
    Task DeleteAsync(int id);
}
