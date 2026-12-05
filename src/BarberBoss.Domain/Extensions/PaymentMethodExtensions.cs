using BarberBoss.Domain.Enums;
using BarberBoss.Domain.Reports;

namespace BarberBoss.Domain.Extensions;

public static class PaymentMethodExtensions
{
    public static string PaymentMethodToString(this PaymentMethod paymentMethod)
    {
        return paymentMethod switch
        {
            PaymentMethod.Cash => ResourceReportGenerationMessages.CASH,
            PaymentMethod.DebitCard => ResourceReportGenerationMessages.DEBIT_CARD,
            PaymentMethod.CreditCard => ResourceReportGenerationMessages.CREDIT_CARD,
            PaymentMethod.EletronicTransfer => ResourceReportGenerationMessages.ELECTRONIC_TRANSFER,
            _ => string.Empty
        };
    }
}
