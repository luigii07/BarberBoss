using BarberBoss.Communication.Enums;
using BarberBoss.Communication.Requests;
using Bogus;

namespace CommomUtilitiesTest.Requests;

public static class RequestBillingJsonBuilder
{
    public static RequestBillingJson Build()
    {
        return new Faker<RequestBillingJson>()
            .RuleFor(billing => billing.Date, faker => DateOnly.FromDateTime(faker.Date.Future()))
            .RuleFor(billing => billing.BarberName, faker => faker.Person.FullName)
            .RuleFor(billing => billing.ClientName, faker => faker.Person.FullName)
            .RuleFor(billing => billing.ServiceName, faker => faker.Commerce.ProductName())
            .RuleFor(billing => billing.Amount, faker => faker.Random.Decimal(min: 1, max: 1000))
            .RuleFor(billing => billing.PaymentMethod, faker => faker.PickRandom<PaymentMethod>())
            .RuleFor(billing => billing.Status, faker => faker.PickRandom<Status>())
            .RuleFor(billing => billing.Notes, faker => faker.Lorem.Sentence());
    }
}