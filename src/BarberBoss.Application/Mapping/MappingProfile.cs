using BarberBoss.Communication.Requests;
using BarberBoss.Communication.Responses;
using BarberBoss.Domain.Entities;
using Riok.Mapperly.Abstractions;

namespace BarberBoss.Application.Mapping;

[Mapper]
public partial class MappingProfile
{
    [MapperIgnoreTarget(nameof(User.Id))]
    [MapperIgnoreTarget(nameof(User.Role))]
    [MapperIgnoreTarget(nameof(User.CreatedAt))]
    [MapperIgnoreTarget(nameof(User.UpdatedAt))]
    [MapperIgnoreTarget(nameof(User.Billings))]
    public partial User Map(RequestRegisterUserJson user);

    [MapperIgnoreTarget(nameof(Billing.Id))]
    [MapperIgnoreTarget(nameof(Billing.CreatedAt))]
    [MapperIgnoreTarget(nameof(Billing.UpdatedAt))]
    [MapperIgnoreTarget(nameof(Billing.UserId))]
    [MapperIgnoreTarget(nameof(Billing.User))]
    public partial Billing Map(RequestBillingJson billing);

    [MapperIgnoreSource(nameof(Billing.Id))]
    [MapperIgnoreSource(nameof(Billing.Date))]
    [MapperIgnoreSource(nameof(Billing.BarberName))]
    [MapperIgnoreSource(nameof(Billing.ClientName))]
    [MapperIgnoreSource(nameof(Billing.PaymentMethod))]
    [MapperIgnoreSource(nameof(Billing.Notes))]
    [MapperIgnoreSource(nameof(Billing.Status))]
    [MapperIgnoreSource(nameof(Billing.CreatedAt))]
    [MapperIgnoreSource(nameof(Billing.UpdatedAt))]
    [MapperIgnoreSource(nameof(Billing.UserId))]
    [MapperIgnoreSource(nameof(Billing.User))]
    public partial ResponseRegisteredBillingJson Map(Billing billing);

    [MapperIgnoreSource(nameof(Billing.BarberName))]
    [MapperIgnoreSource(nameof(Billing.ClientName))]
    [MapperIgnoreSource(nameof(Billing.PaymentMethod))]
    [MapperIgnoreSource(nameof(Billing.Notes))]
    [MapperIgnoreSource(nameof(Billing.CreatedAt))]
    [MapperIgnoreSource(nameof(Billing.UpdatedAt))]
    [MapperIgnoreSource(nameof(Billing.UserId))]
    [MapperIgnoreSource(nameof(Billing.User))]
    public partial ResponseShortBillingJson MapToShort(Billing billing);

    [MapperIgnoreSource(nameof(Billing.UserId))]
    [MapperIgnoreSource(nameof(Billing.User))]
    public partial ResponseBillingJson MapToResponse(Billing billing);

    [MapperIgnoreTarget(nameof(Billing.Id))]
    [MapperIgnoreTarget(nameof(Billing.CreatedAt))]
    [MapperIgnoreTarget(nameof(Billing.UpdatedAt))]
    [MapperIgnoreTarget(nameof(Billing.UserId))]
    [MapperIgnoreTarget(nameof(Billing.User))]
    public partial void Map(RequestBillingJson request, Billing billing);

    [MapperIgnoreSource(nameof(User.Id))]
    [MapperIgnoreSource(nameof(User.Password))]
    [MapperIgnoreSource(nameof(User.Role))]
    [MapperIgnoreSource(nameof(User.Billings))]
    [MapperIgnoreSource(nameof(User.CreatedAt))]
    [MapperIgnoreSource(nameof(User.UpdatedAt))]
    public partial ResponseUserProfileJson Map(User user);
}
