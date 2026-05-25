using GymManagementSystem.Domain.Common;
using GymManagementSystem.Domain.Enums;

namespace GymManagementSystem.Domain.Entities;

public class Member : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public DateTime RegistrationDate { get; set; }
    public MemberStatus Status { get; set; }

    public string FullName => $"{FirstName} {LastName}";

    public void Activate()
    {
        Status = MemberStatus.Active;
    }

    public void Deactivate()
    {
        Status = MemberStatus.Passive;
    }
}
