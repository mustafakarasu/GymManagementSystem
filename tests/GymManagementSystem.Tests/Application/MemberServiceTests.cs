using GymManagementSystem.Application.Services;
using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Domain.Enums;
using GymManagementSystem.Tests.Fakes;

namespace GymManagementSystem.Tests.Application;

public class MemberServiceTests
{
    [Fact]
    public async Task CreateAsync_ShouldCreateActiveMember_WhenValuesAreValid()
    {
        var repository = new FakeMemberRepository();
        var unitOfWork = new FakeUnitOfWork();
        var service = new MemberService(repository, unitOfWork);

        var result = await service.CreateAsync("Ali", "Yılmaz", "05550000000", "ali@example.com", new DateTime(2000, 1, 1));

        Assert.Equal(MemberStatus.Active, result.Status);
        Assert.Equal("Ali Yılmaz", result.FullName);
        Assert.Equal(1, unitOfWork.SaveChangesCallCount);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowArgumentException_WhenFirstNameIsEmpty()
    {
        var service = new MemberService(new FakeMemberRepository(), new FakeUnitOfWork());

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateAsync("", "Yılmaz", "05550000000", "ali@example.com", new DateTime(2000, 1, 1)));
    }

    [Fact]
    public async Task DeactivateAsync_ShouldSetMemberPassive_WhenMemberExists()
    {
        var repository = new FakeMemberRepository();
        await repository.AddAsync(new Member { Id = 1, Status = MemberStatus.Active });
        var service = new MemberService(repository, new FakeUnitOfWork());

        await service.DeactivateAsync(1);
        var member = await repository.GetByIdAsync(1);

        Assert.Equal(MemberStatus.Passive, member!.Status);
    }

    [Fact]
    public async Task ActivateAsync_ShouldSetMemberActive_WhenMemberExists()
    {
        var repository = new FakeMemberRepository();
        await repository.AddAsync(new Member { Id = 1, Status = MemberStatus.Passive });
        var service = new MemberService(repository, new FakeUnitOfWork());

        await service.ActivateAsync(1);
        var member = await repository.GetByIdAsync(1);

        Assert.Equal(MemberStatus.Active, member!.Status);
    }
}
