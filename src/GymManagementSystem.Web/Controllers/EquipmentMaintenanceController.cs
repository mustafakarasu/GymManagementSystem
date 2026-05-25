using GymManagementSystem.Application.Interfaces.Services;
using GymManagementSystem.Web.Helpers;
using GymManagementSystem.Web.ViewModels.EquipmentMaintenance;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.Web.Controllers;

public class EquipmentMaintenanceController : Controller
{
    private readonly IEquipmentMaintenanceService _equipmentMaintenanceService;
    private readonly IEquipmentService _equipmentService;

    public EquipmentMaintenanceController(
        IEquipmentMaintenanceService equipmentMaintenanceService,
        IEquipmentService equipmentService)
    {
        _equipmentMaintenanceService = equipmentMaintenanceService;
        _equipmentService = equipmentService;
    }

    public async Task<IActionResult> Index()
    {
        var records = await _equipmentMaintenanceService.GetAllAsync();
        var equipment = await _equipmentService.GetAllAsync();
        var equipmentNames = equipment.ToDictionary(item => item.Id, item => item.Name);

        var model = records.Select(record => new EquipmentMaintenanceListItemViewModel
        {
            Id = record.Id,
            EquipmentId = record.EquipmentId,
            EquipmentName = equipmentNames.GetValueOrDefault(record.EquipmentId, $"Spor Aleti #{record.EquipmentId}"),
            MaintenanceDate = record.MaintenanceDate,
            Description = record.Description,
            Cost = record.Cost,
            StatusText = DisplayTextHelper.GetMaintenanceStatusText(record.Status)
        }).ToList();

        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var record = await _equipmentMaintenanceService.GetByIdAsync(id);
        if (record is null)
        {
            return NotFound();
        }

        var equipment = await _equipmentService.GetByIdAsync(record.EquipmentId);

        var model = new EquipmentMaintenanceDetailViewModel
        {
            Id = record.Id,
            EquipmentId = record.EquipmentId,
            EquipmentName = equipment?.Name ?? $"Spor Aleti #{record.EquipmentId}",
            MaintenanceDate = record.MaintenanceDate,
            Description = record.Description,
            Cost = record.Cost,
            StatusText = DisplayTextHelper.GetMaintenanceStatusText(record.Status)
        };

        return View(model);
    }

    public async Task<IActionResult> Create()
    {
        var model = new EquipmentMaintenanceCreateViewModel
        {
            MaintenanceDate = DateTime.Today
        };

        await LoadDropdownsAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EquipmentMaintenanceCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync(model);
            return View(model);
        }

        try
        {
            await _equipmentMaintenanceService.CreateAsync(
                model.EquipmentId,
                model.MaintenanceDate,
                model.Description,
                model.Cost);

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
    public async Task<IActionResult> MarkAsCompleted(int id)
    {
        try
        {
            await _equipmentMaintenanceService.MarkAsCompletedAsync(id);
            TempData["SuccessMessage"] = "Bakım kaydı tamamlandı.";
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
            await _equipmentMaintenanceService.MarkAsCancelledAsync(id);
            TempData["SuccessMessage"] = "Bakım kaydı iptal edildi.";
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
            await _equipmentMaintenanceService.DeleteAsync(id);
            TempData["SuccessMessage"] = "Bakım kaydı silindi.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadDropdownsAsync(EquipmentMaintenanceCreateViewModel model)
    {
        var equipment = await _equipmentService.GetAllAsync();

        model.Equipment = equipment.Select(item => new SelectListItem
        {
            Value = item.Id.ToString(),
            Text = $"{item.Name} ({item.SerialNumber})"
        }).ToList();
    }
}
