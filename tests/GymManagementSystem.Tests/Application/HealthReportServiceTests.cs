using GymManagementSystem.Application.Services;
using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Domain.Enums;
using GymManagementSystem.Tests.Fakes;

namespace GymManagementSystem.Tests.Application;

public class HealthReportServiceTests
{
    [Fact]
    public async Task CreateAsync_ShouldCreateWaitingHealthReport_WhenMemberExists()
    {
        var memberRepository = new FakeMemberRepository();
        await memberRepository.AddAsync(new Member { Id = 1 });
        var service = new HealthReportService(new FakeHealthReportRepository(), memberRepository, new FakeUnitOfWork());

        var result = await service.CreateAsync(1, DateTime.Today, DateTime.Today.AddYears(1), "Uygundur");

        Assert.Equal(HealthReportStatus.Waiting, result.Status);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowInvalidOperationException_WhenMemberDoesNotExist()
    {
        var service = new HealthReportService(new FakeHealthReportRepository(), new FakeMemberRepository(), new FakeUnitOfWork());

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateAsync(1, DateTime.Today, DateTime.Today.AddYears(1), null));
    }

    [Fact]
    public async Task ApproveAsync_ShouldSetStatusApproved_WhenReportExists()
    {
        var repository = new FakeHealthReportRepository();
        await repository.AddAsync(new HealthReport { Id = 1, Status = HealthReportStatus.Waiting });
        var service = new HealthReportService(repository, new FakeMemberRepository(), new FakeUnitOfWork());

        await service.ApproveAsync(1);
        var report = await repository.GetByIdAsync(1);

        Assert.Equal(HealthReportStatus.Approved, report!.Status);
    }

    [Fact]
    public async Task HasValidHealthReportAsync_ShouldReturnTrue_WhenApprovedReportExists()
    {
        var repository = new FakeHealthReportRepository();
        await repository.AddAsync(new HealthReport
        {
            Id = 1,
            MemberId = 5,
            ReportDate = DateTime.Today.AddDays(-1),
            ExpireDate = DateTime.Today.AddDays(10),
            Status = HealthReportStatus.Approved
        });
        var service = new HealthReportService(repository, new FakeMemberRepository(), new FakeUnitOfWork());

        var result = await service.HasValidHealthReportAsync(5, DateTime.Today);

        Assert.True(result);
    }

    [Fact]
    public async Task HasValidHealthReportAsync_ShouldReturnFalse_WhenReportIsNotApproved()
    {
        var repository = new FakeHealthReportRepository();
        await repository.AddAsync(new HealthReport
        {
            Id = 1,
            MemberId = 5,
            ReportDate = DateTime.Today.AddDays(-1),
            ExpireDate = DateTime.Today.AddDays(10),
            Status = HealthReportStatus.Waiting
        });
        var service = new HealthReportService(repository, new FakeMemberRepository(), new FakeUnitOfWork());

        var result = await service.HasValidHealthReportAsync(5, DateTime.Today);

        Assert.False(result);
    }
}
