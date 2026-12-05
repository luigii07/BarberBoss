using BarberBoss.Domain.Entities;
using BarberBoss.Domain.Repositories.Billings;
using Moq;

namespace CommomUtilitiesTest.Repositories;

public class BillingsUpdateOnlyRepositoryBuilder
{
    private readonly Mock<IBillingsUpdateOnlyRepository> _repository;

    public BillingsUpdateOnlyRepositoryBuilder()
    {
        _repository = new Mock<IBillingsUpdateOnlyRepository>();
    }

    public BillingsUpdateOnlyRepositoryBuilder GetById(User user, Billing billing)
    {
        _repository.Setup(repository => repository.GetById(billing.Id, user)).ReturnsAsync(billing);

        return this;
    }

    public IBillingsUpdateOnlyRepository Build()
    {
        return _repository.Object;
    }
}
