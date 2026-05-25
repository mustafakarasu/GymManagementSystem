using GymManagementSystem.Application.Interfaces.Services;
using GymManagementSystem.Web.Helpers;
using GymManagementSystem.Web.ViewModels.Equipment;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Web.Controllers;

public class EquipmentController : Controller
{
    private readonly IEquipmentService _equipmentService;

    public EquipmentController(IEquipmentService equipmentService)
    {
        _equipmentService = equipmentService;
    }

    public async Task<IActionResult> Index()
    {
        var equipment = await _equipmentService.GetAllAsync();

        var model = equipment.Select(item => new EquipmentListItemViewModel
        {
            Id = item.Id,
            Name = item.Name,
            SerialNumber = item.SerialNumber,
            PurchaseDate = item.PurchaseDate,
            StatusText = DisplayTextHelper.GetEquipmentStatusText(item.Status)
        }).ToList();

        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var equipment = await _equipmentService.GetByIdAsync(id);
        if (equipment is null)
        {
            return NotFound();
        }

        var model = new EquipmentDetailViewModel
        {
            Id = equipment.Id,
            Name = equipment.Name,
            SerialNumber = equipment.SerialNumber,
            PurchaseDate = equipment.PurchaseDate,
            StatusText = DisplayTextHelper.GetEquipmentStatusText(equipment.Status)
        };

        return View(model);
    }

    public IActionResult Create()
    {
        return View(new EquipmentCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EquipmentCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            await _equipmentService.CreateAsync(
                model.Name,
                model.SerialNumber,
                model.PurchaseDate);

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
    public async Task<IActionResult> MarkAsActive(int id)
    {
        try
        {
            await _equipmentService.MarkAsActiveAsync(id);
            TempData["SuccessMessage"] = "Spor aleti aktif hale getirildi.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAsInMaintenance(int id)
    {
        try
        {
            await _equipmentService.MarkAsInMaintenanceAsync(id);
            TempData["SuccessMessage"] = "Spor aleti bakımda olarak işaretlendi.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAsOutOfService(int id)
    {
        try
        {
            await _equipmentService.MarkAsOutOfServiceAsync(id);
            TempData["SuccessMessage"] = "Spor aleti kullanım dışı olarak işaretlendi.";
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
            await _equipmentService.DeleteAsync(id);
            TempData["SuccessMessage"] = "Spor aleti silindi.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}
