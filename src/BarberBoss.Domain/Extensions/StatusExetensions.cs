using BarberBoss.Domain.Enums;
using BarberBoss.Domain.Reports;

namespace BarberBoss.Domain.Extensions;

public static class StatusExetensions
{
    public static string StatusToString(this Status status)
    {
        return status switch
        {
            Status.Paid => ResourceReportGenerationMessages.PAID,
            Status.Canceled => ResourceReportGenerationMessages.CANCELED,
            _ => string.Empty,
        };
    }
}
