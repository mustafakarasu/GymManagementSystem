using GymManagementSystem.Application.Interfaces.Services;
using GymManagementSystem.Web.Helpers;
using GymManagementSystem.Web.ViewModels.Members;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Web.Controllers;

public class MembersController : Controller
{
    private readonly IMemberService _memberService;

    public MembersController(IMemberService memberService)
    {
        _memberService = memberService;
    }

    public async Task<IActionResult> Index()
    {
        var members = await _memberService.GetAllAsync();

        var model = members.Select(member => new MemberListItemViewModel
        {
            Id = member.Id,
            FullName = member.FullName,
            PhoneNumber = member.PhoneNumber,
            Email = member.Email,
            RegistrationDate = member.RegistrationDate,
            StatusText = DisplayTextHelper.GetMemberStatusText(member.Status)
        }).ToList();

        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var member = await _memberService.GetByIdAsync(id);
        if (member is null)
        {
            return NotFound();
        }

        var model = new MemberDetailViewModel
        {
            Id = member.Id,
            FirstName = member.FirstName,
            LastName = member.LastName,
            FullName = member.FullName,
            PhoneNumber = member.PhoneNumber,
            Email = member.Email,
            BirthDate = member.BirthDate,
            RegistrationDate = member.RegistrationDate,
            StatusText = DisplayTextHelper.GetMemberStatusText(member.Status)
        };

        return View(model);
    }

    public IActionResult Create()
    {
        return View(new MemberCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MemberCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            await _memberService.CreateAsync(
                model.FirstName,
                model.LastName,
                model.PhoneNumber,
                model.Email,
                model.BirthDate);

            TempData["SuccessMessage"] = "Kayıt başarıyla oluşturuldu.";
            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(model);
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Activate(int id)
    {
        try
        {
            await _memberService.ActivateAsync(id);
            TempData["SuccessMessage"] = "Üye aktif hale getirildi.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(int id)
    {
        try
        {
            await _memberService.DeactivateAsync(id);
            TempData["SuccessMessage"] = "Üye pasif hale getirildi.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _memberService.DeleteAsync(id);
            TempData["SuccessMessage"] = "Üye silindi.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}
