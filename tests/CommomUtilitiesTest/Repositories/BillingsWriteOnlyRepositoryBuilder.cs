using BarberBoss.Domain.Repositories.Billings;
using Moq;

namespace CommomUtilitiesTest.Repositories;

public class BillingsWriteOnlyRepositoryBuilder
{
    public static IBillingsWriteOnlyRepository Build()
    {
        var mock = new Mock<IBillingsWriteOnlyRepository>();

        return mock.Object;
    }
}
