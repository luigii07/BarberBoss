using BarberBoss.Domain.Entities;

namespace WebApi.Tests.Resources;

public class BillingIdentityManager
{
    private readonly Guid _id;
    private readonly DateOnly _date;

    public BillingIdentityManager(Billing billing)
    {
        _id = billing.Id;
        _date = billing.Date;
    }

    public Guid GetId() => _id;
    public DateOnly GetDate() => _date;
}
