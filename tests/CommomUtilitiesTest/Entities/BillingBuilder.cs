using BarberBoss.Domain.Entities;
using BarberBoss.Domain.Enums;
using Bogus;

namespace CommomUtilitiesTest.Entities;

public class BillingBuilder
{
    public static Billing Build(User user)
    {
        return new Faker<Billing>()
            .RuleFor(b => b.Id, _ => Guid.NewGuid())
            .RuleFor(b => b.Date, faker => faker.Date.FutureDateOnly())
            .RuleFor(b => b.BarberName, faker => faker.Person.FirstName)
            .RuleFor(b => b.ClientName, faker => faker.Person.FirstName)
            .RuleFor(b => b.ServiceName, faker => faker.Commerce.ProductName())
            .RuleFor(b => b.Amount, faker => faker.Random.Decimal(min: 10, max: 500))
            .RuleFor(b => b.PaymentMethod, faker => faker.PickRandom<PaymentMethod>())
            .RuleFor(b => b.Status, faker => faker.PickRandom<Status>())
            .RuleFor(b => b.Notes, faker => faker.Lorem.Sentence())
            .RuleFor(b => b.UserId, _ => user.Id)
            .RuleFor(b => b.User, _ => user);
    }

    public static List<Billing> Collection(User user, uint count = 3)
    {
        var billings = new List<Billing>();

        for (int i = 0; i < count; i++)
        {
            var billing = Build(user);

            billings.Add(billing);
        }

        return billings;
    }
}
