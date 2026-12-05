using BarberBoss.Communication.Requests;
using BarberBoss.Domain.Entities;
using BarberBoss.Domain.Pagination;
using BarberBoss.Domain.Repositories.Billings;
using Moq;

namespace CommomUtilitiesTest.Repositories;

public class BillingsReadOnlyRepositoryBuilder
{
    private readonly Mock<IBillingsReadOnlyRepository> _repository;

    public BillingsReadOnlyRepositoryBuilder()
    {
        _repository = new Mock<IBillingsReadOnlyRepository>();
    }

    public BillingsReadOnlyRepositoryBuilder GetById(User user, Billing billing)
    {
        _repository.Setup(repository => repository.GetById(user, billing.Id.ToString())).ReturnsAsync(billing);

        return this;
    }

    public BillingsReadOnlyRepositoryBuilder GetAll(User user, List<Billing> billings, RequestPaginationJson request)
    {
        var items = billings
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        var response = new PaginationResult<Billing>
        {
            Items = items,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalRecords = billings.Count
        };

        _repository
            .Setup(repository => repository.GetAll(user, It.IsAny<PaginationParams>()))
            .ReturnsAsync(response);

        return this;
    }

    public BillingsReadOnlyRepositoryBuilder FilterByMonth(User user, List<Billing> billings)
    {
        _repository.Setup(repository => repository.FilterByMonth(user, It.IsAny<DateOnly>())).ReturnsAsync(billings);

        return this;
    }

    public IBillingsReadOnlyRepository Build()
    {
        return _repository.Object;
    }
}
