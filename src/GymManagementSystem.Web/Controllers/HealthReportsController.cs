using GymManagementSystem.Application.Interfaces.Services;
using GymManagementSystem.Web.Helpers;
using GymManagementSystem.Web.ViewModels.HealthReports;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.Web.Controllers;

public class HealthReportsController : Controller
{
    private readonly IHealthReportService _healthReportService;
    private readonly IMemberService _memberService;

    public HealthReportsController(IHealthReportService healthReportService, IMemberService memberService)
    {
        _healthReportService = healthReportService;
        _memberService = memberService;
    }

    public async Task<IActionResult> Index()
    {
        var reports = await _healthReportService.GetAllAsync();
        var members = await _memberService.GetAllAsync();
        var memberNames = members.ToDictionary(member => member.Id, member => member.FullName);

        var model = reports.Select(report => new HealthReportListItemViewModel
        {
            Id = report.Id,
            MemberId = report.MemberId,
            MemberName = memberNames.GetValueOrDefault(report.MemberId, $"Üye #{report.MemberId}"),
            ReportDate = report.ReportDate,
            ExpireDate = report.ExpireDate,
            StatusText = DisplayTextHelper.GetHealthReportStatusText(report.Status)
        }).ToList();

        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var report = await _healthReportService.GetByIdAsync(id);
        if (report is null)
        {
            return NotFound();
        }

        var member = await _memberService.GetByIdAsync(report.MemberId);

        var model = new HealthReportDetailViewModel
        {
            Id = report.Id,
            MemberId = report.MemberId,
            MemberName = member?.FullName ?? $"Üye #{report.MemberId}",
            ReportDate = report.ReportDate,
            ExpireDate = report.ExpireDate,
            StatusText = DisplayTextHelper.GetHealthReportStatusText(report.Status),
            Description = report.Description
        };

        return View(model);
    }

    public async Task<IActionResult> Create()
    {
        var model = new HealthReportCreateViewModel
        {
            ReportDate = DateTime.Today,
            ExpireDate = DateTime.Today.AddYears(1)
        };

        await LoadDropdownsAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(HealthReportCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync(model);
            return View(model);
        }

        try
        {
            await _healthReportService.CreateAsync(
                model.MemberId,
                model.ReportDate,
                model.ExpireDate,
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
    public async Task<IActionResult> Approve(int id)
    {
        try
        {
            await _healthReportService.ApproveAsync(id);
            TempData["SuccessMessage"] = "Sağlık raporu onaylandı.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id)
    {
        try
        {
            await _healthReportService.RejectAsync(id);
            TempData["SuccessMessage"] = "Sağlık raporu reddedildi.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Expire(int id)
    {
        try
        {
            await _healthReportService.ExpireAsync(id);
            TempData["SuccessMessage"] = "Sağlık raporu süresi dolmuş olarak işaretlendi.";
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
            await _healthReportService.DeleteAsync(id);
            TempData["SuccessMessage"] = "Sağlık raporu silindi.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadDropdownsAsync(HealthReportCreateViewModel model)
    {
        var members = await _memberService.GetAllAsync();

        model.Members = members.Select(member => new SelectListItem
        {
            Value = member.Id.ToString(),
            Text = member.FullName
        }).ToList();
    }
}
