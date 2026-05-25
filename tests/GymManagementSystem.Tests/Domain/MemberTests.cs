using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Domain.Enums;

namespace GymManagementSystem.Tests.Domain;

public class MemberTests
{
    [Fact]
    public void Activate_ShouldSetStatusActive()
    {
        var member = new Member { Status = MemberStatus.Passive };

        member.Activate();

        Assert.Equal(MemberStatus.Active, member.Status);
    }

    [Fact]
    public void Deactivate_ShouldSetStatusPassive()
    {
        var member = new Member { Status = MemberStatus.Active };

        member.Deactivate();

        Assert.Equal(MemberStatus.Passive, member.Status);
    }

    [Fact]
    public void FullName_ShouldReturnFirstNameAndLastName()
    {
        var member = new Member { FirstName = "Ali", LastName = "Yılmaz" };

        Assert.Equal("Ali Yılmaz", member.FullName);
    }
}
