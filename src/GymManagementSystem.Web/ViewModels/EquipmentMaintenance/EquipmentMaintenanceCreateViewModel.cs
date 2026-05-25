using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.Web.ViewModels.EquipmentMaintenance;

public class EquipmentMaintenanceCreateViewModel
{
    public int EquipmentId { get; set; }
    public DateTime MaintenanceDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Cost { get; set; }
    public List<SelectListItem> Equipment { get; set; } = new();
}
