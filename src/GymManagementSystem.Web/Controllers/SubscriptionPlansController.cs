using GymManagementSystem.Application.Interfaces.Services;
using GymManagementSystem.Web.ViewModels.SubscriptionPlans;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Web.Controllers;

public class SubscriptionPlansController : Controller
{
    private readonly ISubscriptionPlanService _subscriptionPlanService;

    public SubscriptionPlansController(ISubscriptionPlanService subscriptionPlanService)
    {
        _subscriptionPlanService = subscriptionPlanService;
    }

    public async Task<IActionResult> Index()
    {
        var plans = await _subscriptionPlanService.GetAllAsync();

        var model = plans.Select(plan => new SubscriptionPlanListItemViewModel
        {
            Id = plan.Id,
            Name = plan.Name,
            Price = plan.Price,
            DurationInDays = plan.DurationInDays,
            IsActiveText = plan.IsActive ? "Aktif" : "Pasif"
        }).ToList();

        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var plan = await _subscriptionPlanService.GetByIdAsync(id);
        if (plan is null)
        {
            return NotFound();
        }

        var model = new SubscriptionPlanDetailViewModel
        {
            Id = plan.Id,
            Name = plan.Name,
            Description = plan.Description,
            Price = plan.Price,
            DurationInDays = plan.DurationInDays,
            IsActiveText = plan.IsActive ? "Aktif" : "Pasif"
        };

        return View(model);
    }

    public IActionResult Create()
    {
        return View(new SubscriptionPlanCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SubscriptionPlanCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            await _subscriptionPlanService.CreateAsync(
                model.Name,
                model.Description,
                model.Price,
                model.DurationInDays);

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
            await _subscriptionPlanService.ActivateAsync(id);
            TempData["SuccessMessage"] = "Paket aktif hale getirildi.";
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
            await _subscriptionPlanService.DeactivateAsync(id);
            TempData["SuccessMessage"] = "Paket pasif hale getirildi.";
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
            await _subscriptionPlanService.DeleteAsync(id);
            TempData["SuccessMessage"] = "Paket silindi.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}
