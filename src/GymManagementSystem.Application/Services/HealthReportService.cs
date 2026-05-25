using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Application.Interfaces.Repositories;
using GymManagementSystem.Application.Interfaces.Services;
using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Domain.Enums;

namespace GymManagementSystem.Application.Services;

public class HealthReportService : IHealthReportService
{
    private readonly IHealthReportRepository _healthReportRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly IUnitOfWork _unitOfWork;

    public HealthReportService(
        IHealthReportRepository healthReportRepository,
        IMemberRepository memberRepository,
        IUnitOfWork unitOfWork)
    {
        _healthReportRepository = healthReportRepository;
        _memberRepository = memberRepository;
        _unitOfWork = unitOfWork;
    }

    public Task<List<HealthReport>> GetAllAsync()
    {
        return _healthReportRepository.GetAllAsync();
    }

    public Task<HealthReport?> GetByIdAsync(int id)
    {
        return _healthReportRepository.GetByIdAsync(id);
    }

    public async Task<HealthReport> CreateAsync(
        int memberId,
        DateTime reportDate,
        DateTime expireDate,
        string? description)
    {
        if (!await _memberRepository.ExistsAsync(memberId))
        {
            throw new InvalidOperationException("Üye bulunamadı.");
        }

        if (expireDate < reportDate)
        {
            throw new ArgumentException("Geçerlilik tarihi rapor tarihinden önce olamaz.", nameof(expireDate));
        }

        var healthReport = new HealthReport
        {
            MemberId = memberId,
            ReportDate = reportDate,
            ExpireDate = expireDate,
            Description = description,
            Status = HealthReportStatus.Waiting,
            CreatedAt = DateTime.UtcNow
        };

        await _healthReportRepository.AddAsync(healthReport);
        await _unitOfWork.SaveChangesAsync();

        return healthReport;
    }

    public async Task ApproveAsync(int id)
    {
        var report = await GetRequiredReportAsync(id);
        report.Approve();
        report.UpdatedAt = DateTime.UtcNow;
        _healthReportRepository.Update(report);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task RejectAsync(int id)
    {
        var report = await GetRequiredReportAsync(id);
        report.Reject();
        report.UpdatedAt = DateTime.UtcNow;
        _healthReportRepository.Update(report);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ExpireAsync(int id)
    {
        var report = await GetRequiredReportAsync(id);
        report.Expire();
        report.UpdatedAt = DateTime.UtcNow;
        _healthReportRepository.Update(report);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<bool> HasValidHealthReportAsync(int memberId, DateTime date)
    {
        var reports = await _healthReportRepository.GetAllAsync();

        return reports.Any(report =>
            report.MemberId == memberId &&
            report.Status == HealthReportStatus.Approved &&
            report.IsValidOn(date));
    }

    public async Task DeleteAsync(int id)
    {
        var report = await GetRequiredReportAsync(id);
        report.UpdatedAt = DateTime.UtcNow;
        _healthReportRepository.Delete(report);
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<HealthReport> GetRequiredReportAsync(int id)
    {
        var report = await _healthReportRepository.GetByIdAsync(id);
        if (report is null)
        {
            throw new InvalidOperationException("Sağlık raporu bulunamadı.");
        }

        return report;
    }
}
