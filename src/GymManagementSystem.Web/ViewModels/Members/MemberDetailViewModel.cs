namespace GymManagementSystem.Web.ViewModels.Members;

public class MemberDetailViewModel
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public DateTime RegistrationDate { get; set; }
    public string StatusText { get; set; } = string.Empty;
}
