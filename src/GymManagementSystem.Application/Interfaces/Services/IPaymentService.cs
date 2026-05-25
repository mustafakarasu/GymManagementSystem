using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Domain.Enums;

namespace GymManagementSystem.Application.Interfaces.Services;

public interface IPaymentService
{
    Task<List<Payment>> GetAllAsync();
    Task<Payment?> GetByIdAsync(int id);
    Task<Payment> CreateAsync(int memberId, int subscriptionId, decimal amount, PaymentMethod paymentMethod, string? description);
    Task MarkAsPaidAsync(int id);
    Task MarkAsCancelledAsync(int id);
    Task DeleteAsync(int id);
}
