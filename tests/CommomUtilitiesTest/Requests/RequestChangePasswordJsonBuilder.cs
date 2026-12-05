using BarberBoss.Communication.Requests;
using Bogus;

namespace CommomUtilitiesTest.Requests;

public class RequestChangePasswordJsonBuilder
{
    public static RequestChangePasswordJson Build()
    {
        return new Faker<RequestChangePasswordJson>()
            .RuleFor(request => request.Password, faker => faker.Internet.Password(length: 6))
            .RuleFor(request => request.NewPassword, faker => faker.Internet.Password(length: 6));
    }
}
