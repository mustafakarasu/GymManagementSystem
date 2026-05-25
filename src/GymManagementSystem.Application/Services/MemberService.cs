using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Application.Interfaces.Repositories;
using GymManagementSystem.Application.Interfaces.Services;
using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Domain.Enums;

namespace GymManagementSystem.Application.Services;

public class MemberService : IMemberService
{
    private readonly IMemberRepository _memberRepository;
    private readonly IUnitOfWork _unitOfWork;

    public MemberService(IMemberRepository memberRepository, IUnitOfWork unitOfWork)
    {
        _memberRepository = memberRepository;
        _unitOfWork = unitOfWork;
    }

    public Task<List<Member>> GetAllAsync()
    {
        return _memberRepository.GetAllAsync();
    }

    public Task<Member?> GetByIdAsync(int id)
    {
        return _memberRepository.GetByIdAsync(id);
    }

    public async Task<Member> CreateAsync(
        string firstName,
        string lastName,
        string phoneNumber,
        string email,
        DateTime birthDate)
    {
        if (string.IsNullOrWhiteSpace(firstName))
        {
            throw new ArgumentException("Ad boş olamaz.", nameof(firstName));
        }

        if (string.IsNullOrWhiteSpace(lastName))
        {
            throw new ArgumentException("Soyad boş olamaz.", nameof(lastName));
        }

        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            throw new ArgumentException("Telefon numarası boş olamaz.", nameof(phoneNumber));
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("E-posta boş olamaz.", nameof(email));
        }

        var now = DateTime.UtcNow;

        var member = new Member
        {
            FirstName = firstName,
            LastName = lastName,
            PhoneNumber = phoneNumber,
            Email = email,
            BirthDate = birthDate,
            RegistrationDate = now,
            Status = MemberStatus.Active,
            CreatedAt = now
        };

        await _memberRepository.AddAsync(member);
        await _unitOfWork.SaveChangesAsync();

        return member;
    }

    public async Task ActivateAsync(int id)
    {
        var member = await _memberRepository.GetByIdAsync(id);
        if (member is null)
        {
            throw new InvalidOperationException("Üye bulunamadı.");
        }

        member.Activate();
        member.UpdatedAt = DateTime.UtcNow;
        _memberRepository.Update(member);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeactivateAsync(int id)
    {
        var member = await _memberRepository.GetByIdAsync(id);
        if (member is null)
        {
            throw new InvalidOperationException("Üye bulunamadı.");
        }

        member.Deactivate();
        member.UpdatedAt = DateTime.UtcNow;
        _memberRepository.Update(member);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var member = await _memberRepository.GetByIdAsync(id);
        if (member is null)
        {
            throw new InvalidOperationException("Üye bulunamadı.");
        }

        member.UpdatedAt = DateTime.UtcNow;
        _memberRepository.Delete(member);
        await _unitOfWork.SaveChangesAsync();
    }
}
