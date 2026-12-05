using BarberBoss.Domain.Repositories;
using Moq;

namespace CommomUtilitiesTest.Repositories;

public class UnitOfWorkBuilder
{
    public static IUnitOfWork Build()
    {
        var mock = new Mock<IUnitOfWork>();

        return mock.Object;
    }
}
