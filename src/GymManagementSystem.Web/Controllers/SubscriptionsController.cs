using GymManagementSystem.Application.Interfaces.Services;
using GymManagementSystem.Web.Helpers;
using GymManagementSystem.Web.ViewModels.Subscriptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.Web.Controllers;

public class SubscriptionsController : Controller
{
    private readonly ISubscriptionService _subscriptionService;
    private readonly IMemberService _memberService;
    private readonly ISubscriptionPlanService _subscriptionPlanService;

    public SubscriptionsController(
        ISubscriptionService subscriptionService,
        IMemberService memberService,
        ISubscriptionPlanService subscriptionPlanService)
    {
        _subscriptionService = subscriptionService;
        _memberService = memberService;
        _subscriptionPlanService = subscriptionPlanService;
    }

    public async Task<IActionResult> Index()
    {
        var subscriptions = await _subscriptionService.GetAllAsync();
        var members = await _memberService.GetAllAsync();
        var plans = await _subscriptionPlanService.GetAllAsync();
        var memberNames = members.ToDictionary(member => member.Id, member => member.FullName);
        var planNames = plans.ToDictionary(plan => plan.Id, plan => plan.Name);

        var model = subscriptions.Select(subscription => new SubscriptionListItemViewModel
        {
            Id = subscription.Id,
            MemberId = subscription.MemberId,
            MemberName = memberNames.GetValueOrDefault(subscription.MemberId, $"Üye #{subscription.MemberId}"),
            SubscriptionPlanId = subscription.SubscriptionPlanId,
            SubscriptionPlanName = planNames.GetValueOrDefault(subscription.SubscriptionPlanId, $"Paket #{subscription.SubscriptionPlanId}"),
            StartDate = subscription.StartDate,
            EndDate = subscription.EndDate,
            StatusText = DisplayTextHelper.GetSubscriptionStatusText(subscription.Status)
        }).ToList();

        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var subscription = await _subscriptionService.GetByIdAsync(id);
        if (subscription is null)
        {
            return NotFound();
        }

        var member = await _memberService.GetByIdAsync(subscription.MemberId);
        var plan = await _subscriptionPlanService.GetByIdAsync(subscription.SubscriptionPlanId);

        var model = new SubscriptionDetailViewModel
        {
            Id = subscription.Id,
            MemberId = subscription.MemberId,
            MemberName = member?.FullName ?? $"Üye #{subscription.MemberId}",
            SubscriptionPlanId = subscription.SubscriptionPlanId,
            SubscriptionPlanName = plan?.Name ?? $"Paket #{subscription.SubscriptionPlanId}",
            StartDate = subscription.StartDate,
            EndDate = subscription.EndDate,
            StatusText = DisplayTextHelper.GetSubscriptionStatusText(subscription.Status)
        };

        return View(model);
    }

    public async Task<IActionResult> Create()
    {
        var model = new SubscriptionCreateViewModel
        {
            StartDate = DateTime.Today
        };

        await LoadDropdownsAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SubscriptionCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync(model);
            return View(model);
        }

        try
        {
            await _subscriptionService.StartSubscriptionAsync(
                model.MemberId,
                model.SubscriptionPlanId,
                model.StartDate);

            TempData["SuccessMessage"] = "Kayıt başarıyla oluşturuldu.";
            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError("", ex.Message);
            await LoadDropdownsAsync(model);
            return View(model);
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            await LoadDropdownsAsync(model);
            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        try
        {
            await _subscriptionService.CancelAsync(id);
            TempData["SuccessMessage"] = "Abonelik iptal edildi.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Complete(int id)
    {
        try
        {
            await _subscriptionService.CompleteAsync(id);
            TempData["SuccessMessage"] = "Abonelik tamamlandı.";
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
            await _subscriptionService.DeleteAsync(id);
            TempData["SuccessMessage"] = "Abonelik silindi.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadDropdownsAsync(SubscriptionCreateViewModel model)
    {
        var members = await _memberService.GetAllAsync();
        var plans = await _subscriptionPlanService.GetAllAsync();

        model.Members = members.Select(member => new SelectListItem
        {
            Value = member.Id.ToString(),
            Text = member.FullName
        }).ToList();

        model.SubscriptionPlans = plans.Select(plan => new SelectListItem
        {
            Value = plan.Id.ToString(),
            Text = plan.Name
        }).ToList();
    }
}
