using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Domain.Enums;

namespace GymManagementSystem.Tests.Domain;

public class PaymentTests
{
    [Fact]
    public void MarkAsPaid_ShouldSetStatusPaid()
    {
        var payment = new Payment { Status = PaymentStatus.Pending };

        payment.MarkAsPaid();

        Assert.Equal(PaymentStatus.Paid, payment.Status);
    }

    [Fact]
    public void MarkAsCancelled_ShouldSetStatusCancelled()
    {
        var payment = new Payment { Status = PaymentStatus.Pending };

        payment.MarkAsCancelled();

        Assert.Equal(PaymentStatus.Cancelled, payment.Status);
    }
}
