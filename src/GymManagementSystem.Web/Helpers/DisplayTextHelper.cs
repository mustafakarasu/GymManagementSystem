using GymManagementSystem.Domain.Enums;

namespace GymManagementSystem.Web.Helpers;

public static class DisplayTextHelper
{
    public static string GetMemberStatusText(MemberStatus status)
    {
        return status switch
        {
            MemberStatus.Active => "Aktif",
            MemberStatus.Passive => "Pasif",
            _ => status.ToString()
        };
    }

    public static string GetSubscriptionStatusText(SubscriptionStatus status)
    {
        return status switch
        {
            SubscriptionStatus.Active => "Aktif",
            SubscriptionStatus.Cancelled => "İptal Edildi",
            SubscriptionStatus.Completed => "Tamamlandı",
            SubscriptionStatus.Expired => "Süresi Doldu",
            _ => status.ToString()
        };
    }

    public static string GetPaymentStatusText(PaymentStatus status)
    {
        return status switch
        {
            PaymentStatus.Pending => "Bekliyor",
            PaymentStatus.Paid => "Ödendi",
            PaymentStatus.Cancelled => "İptal Edildi",
            _ => status.ToString()
        };
    }

    public static string GetPaymentMethodText(PaymentMethod method)
    {
        return method switch
        {
            PaymentMethod.Cash => "Nakit",
            PaymentMethod.CreditCard => "Kredi Kartı",
            PaymentMethod.BankTransfer => "Banka Transferi",
            _ => method.ToString()
        };
    }

    public static string GetHealthReportStatusText(HealthReportStatus status)
    {
        return status switch
        {
            HealthReportStatus.Waiting => "Bekliyor",
            HealthReportStatus.Approved => "Onaylandı",
            HealthReportStatus.Rejected => "Reddedildi",
            HealthReportStatus.Expired => "Süresi Doldu",
            _ => status.ToString()
        };
    }

    public static string GetEquipmentStatusText(EquipmentStatus status)
    {
        return status switch
        {
            EquipmentStatus.Active => "Aktif",
            EquipmentStatus.InMaintenance => "Bakımda",
            EquipmentStatus.OutOfService => "Kullanım Dışı",
            _ => status.ToString()
        };
    }

    public static string GetMaintenanceStatusText(MaintenanceStatus status)
    {
        return status switch
        {
            MaintenanceStatus.Planned => "Planlandı",
            MaintenanceStatus.Completed => "Tamamlandı",
            MaintenanceStatus.Cancelled => "İptal Edildi",
            _ => status.ToString()
        };
    }
}
