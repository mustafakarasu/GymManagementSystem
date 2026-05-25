using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Application.Interfaces.Repositories;
using GymManagementSystem.Application.Interfaces.Services;
using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Domain.Enums;

namespace GymManagementSystem.Application.Services;

public class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly ISubscriptionRepository _subscriptionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public PaymentService(
        IPaymentRepository paymentRepository,
        IMemberRepository memberRepository,
        ISubscriptionRepository subscriptionRepository,
        IUnitOfWork unitOfWork)
    {
        _paymentRepository = paymentRepository;
        _memberRepository = memberRepository;
        _subscriptionRepository = subscriptionRepository;
        _unitOfWork = unitOfWork;
    }

    public Task<List<Payment>> GetAllAsync()
    {
        return _paymentRepository.GetAllAsync();
    }

    public Task<Payment?> GetByIdAsync(int id)
    {
        return _paymentRepository.GetByIdAsync(id);
    }

    public async Task<Payment> CreateAsync(
        int memberId,
        int subscriptionId,
        decimal amount,
        PaymentMethod paymentMethod,
        string? description)
    {
        if (!await _memberRepository.ExistsAsync(memberId))
        {
            throw new InvalidOperationException("Üye bulunamadı.");
        }

        if (!await _subscriptionRepository.ExistsAsync(subscriptionId))
        {
            throw new InvalidOperationException("Abonelik bulunamadı.");
        }

        if (amount <= 0)
        {
            throw new ArgumentException("Ödeme tutarı sıfırdan büyük olmalıdır.", nameof(amount));
        }

        var now = DateTime.UtcNow;

        var payment = new Payment
        {
            MemberId = memberId,
            SubscriptionId = subscriptionId,
            Amount = amount,
            PaymentMethod = paymentMethod,
            Description = description,
            PaymentDate = now,
            Status = PaymentStatus.Pending,
            CreatedAt = now
        };

        await _paymentRepository.AddAsync(payment);
        await _unitOfWork.SaveChangesAsync();

        return payment;
    }

    public async Task MarkAsPaidAsync(int id)
    {
        var payment = await GetRequiredPaymentAsync(id);
        payment.MarkAsPaid();
        payment.UpdatedAt = DateTime.UtcNow;
        _paymentRepository.Update(payment);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task MarkAsCancelledAsync(int id)
    {
        var payment = await GetRequiredPaymentAsync(id);
        payment.MarkAsCancelled();
        payment.UpdatedAt = DateTime.UtcNow;
        _paymentRepository.Update(payment);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var payment = await GetRequiredPaymentAsync(id);
        payment.UpdatedAt = DateTime.UtcNow;
        _paymentRepository.Delete(payment);
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<Payment> GetRequiredPaymentAsync(int id)
    {
        var payment = await _paymentRepository.GetByIdAsync(id);
        if (payment is null)
        {
            throw new InvalidOperationException("Ödeme bulunamadı.");
        }

        return payment;
    }
}
