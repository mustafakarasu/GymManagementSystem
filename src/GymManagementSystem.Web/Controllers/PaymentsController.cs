using GymManagementSystem.Application.Interfaces.Services;
using GymManagementSystem.Web.Helpers;
using GymManagementSystem.Web.ViewModels.Payments;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.Web.Controllers;

public class PaymentsController : Controller
{
    private readonly IPaymentService _paymentService;
    private readonly IMemberService _memberService;
    private readonly ISubscriptionService _subscriptionService;
    private readonly ISubscriptionPlanService _subscriptionPlanService;

    public PaymentsController(
        IPaymentService paymentService,
        IMemberService memberService,
        ISubscriptionService subscriptionService,
        ISubscriptionPlanService subscriptionPlanService)
    {
        _paymentService = paymentService;
        _memberService = memberService;
        _subscriptionService = subscriptionService;
        _subscriptionPlanService = subscriptionPlanService;
    }

    public async Task<IActionResult> Index()
    {
        var payments = await _paymentService.GetAllAsync();
        var memberNames = await GetMemberNamesAsync();
        var subscriptionTexts = await GetSubscriptionTextsAsync();

        var model = payments.Select(payment => new PaymentListItemViewModel
        {
            Id = payment.Id,
            MemberId = payment.MemberId,
            MemberName = memberNames.GetValueOrDefault(payment.MemberId, $"Üye #{payment.MemberId}"),
            SubscriptionId = payment.SubscriptionId,
            SubscriptionText = subscriptionTexts.GetValueOrDefault(payment.SubscriptionId, $"Abonelik #{payment.SubscriptionId}"),
            Amount = payment.Amount,
            PaymentDate = payment.PaymentDate,
            PaymentMethodText = DisplayTextHelper.GetPaymentMethodText(payment.PaymentMethod),
            StatusText = DisplayTextHelper.GetPaymentStatusText(payment.Status)
        }).ToList();

        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var payment = await _paymentService.GetByIdAsync(id);
        if (payment is null)
        {
            return NotFound();
        }

        var memberNames = await GetMemberNamesAsync();
        var subscriptionTexts = await GetSubscriptionTextsAsync();

        var model = new PaymentDetailViewModel
        {
            Id = payment.Id,
            MemberId = payment.MemberId,
            MemberName = memberNames.GetValueOrDefault(payment.MemberId, $"Üye #{payment.MemberId}"),
            SubscriptionId = payment.SubscriptionId,
            SubscriptionText = subscriptionTexts.GetValueOrDefault(payment.SubscriptionId, $"Abonelik #{payment.SubscriptionId}"),
            Amount = payment.Amount,
            PaymentDate = payment.PaymentDate,
            PaymentMethodText = DisplayTextHelper.GetPaymentMethodText(payment.PaymentMethod),
            StatusText = DisplayTextHelper.GetPaymentStatusText(payment.Status),
            Description = payment.Description
        };

        return View(model);
    }

    public async Task<IActionResult> Create()
    {
        var model = new PaymentCreateViewModel();
        await LoadDropdownsAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PaymentCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync(model);
            return View(model);
        }

        try
        {
            await _paymentService.CreateAsync(
                model.MemberId,
                model.SubscriptionId,
                model.Amount,
                model.PaymentMethod,
                model.Description);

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
    public async Task<IActionResult> MarkAsPaid(int id)
    {
        try
        {
            await _paymentService.MarkAsPaidAsync(id);
            TempData["SuccessMessage"] = "Ödeme alındı olarak işaretlendi.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAsCancelled(int id)
    {
        try
        {
            await _paymentService.MarkAsCancelledAsync(id);
            TempData["SuccessMessage"] = "Ödeme iptal edildi.";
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
            await _paymentService.DeleteAsync(id);
            TempData["SuccessMessage"] = "Ödeme silindi.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadDropdownsAsync(PaymentCreateViewModel model)
    {
        var members = await _memberService.GetAllAsync();
        var subscriptionTexts = await GetSubscriptionTextsAsync();

        model.Members = members.Select(member => new SelectListItem
        {
            Value = member.Id.ToString(),
            Text = member.FullName
        }).ToList();

        model.Subscriptions = subscriptionTexts.Select(subscription => new SelectListItem
        {
            Value = subscription.Key.ToString(),
            Text = subscription.Value
        }).ToList();
    }

    private async Task<Dictionary<int, string>> GetMemberNamesAsync()
    {
        var members = await _memberService.GetAllAsync();
        return members.ToDictionary(member => member.Id, member => member.FullName);
    }

    private async Task<Dictionary<int, string>> GetSubscriptionTextsAsync()
    {
        var subscriptions = await _subscriptionService.GetAllAsync();
        var memberNames = await GetMemberNamesAsync();
        var plans = await _subscriptionPlanService.GetAllAsync();
        var planNames = plans.ToDictionary(plan => plan.Id, plan => plan.Name);

        return subscriptions.ToDictionary(
            subscription => subscription.Id,
            subscription =>
                $"{memberNames.GetValueOrDefault(subscription.MemberId, $"Üye #{subscription.MemberId}")} - {planNames.GetValueOrDefault(subscription.SubscriptionPlanId, $"Paket #{subscription.SubscriptionPlanId}")}");
    }
}
