namespace GymManagementSystem.Web.ViewModels.EquipmentMaintenance;

public class EquipmentMaintenanceListItemViewModel
{
    public int Id { get; set; }
    public int EquipmentId { get; set; }
    public string EquipmentName { get; set; } = string.Empty;
    public DateTime MaintenanceDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Cost { get; set; }
    public string StatusText { get; set; } = string.Empty;
}
