namespace GymManagementSystem.Web.ViewModels.Members;

public class MemberListItemViewModel
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime RegistrationDate { get; set; }
    public string StatusText { get; set; } = string.Empty;
}
