using BarberBoss.Communication.Requests;
using Bogus;

namespace CommomUtilitiesTest.Requests;

public class RequestPaginationJsonBuilder
{
    public static RequestPaginationJson Build()
    {
        return new Faker<RequestPaginationJson>()
            .RuleFor(r => r.Page, _ => 1)
            .RuleFor(r => r.PageSize, _ => 2);
    }
}
