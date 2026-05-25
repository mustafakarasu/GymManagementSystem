using GymManagementSystem.Domain.Entities;

namespace GymManagementSystem.Application.Interfaces.Services;

public interface IMemberService
{
    Task<List<Member>> GetAllAsync();
    Task<Member?> GetByIdAsync(int id);
    Task<Member> CreateAsync(string firstName, string lastName, string phoneNumber, string email, DateTime birthDate);
    Task ActivateAsync(int id);
    Task DeactivateAsync(int id);
    Task DeleteAsync(int id);
}
