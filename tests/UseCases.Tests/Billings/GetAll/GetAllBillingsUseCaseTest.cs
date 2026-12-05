using BarberBoss.Application.UseCases.Billings.GetAll;
using BarberBoss.Communication.Requests;
using BarberBoss.Domain.Entities;
using CommomUtilitiesTest.Entities;
using CommomUtilitiesTest.Mapper;
using CommomUtilitiesTest.Repositories;
using CommomUtilitiesTest.Requests;
using CommomUtilitiesTest.Services;
using Shouldly;

namespace UseCases.Tests.Billings.GetAll;

public class GetAllBillingsUseCaseTest
{
    [Fact]
    public async Task Success()
    {
        var user = UserBuilder.Build();
        var billings = BillingBuilder.Collection(user);
        var request = RequestPaginationJsonBuilder.Build();

        var useCase = CreateUseCase(user, billings, request);

        var result = await useCase.Execute(request);

        result.Billings.ShouldNotBeNull();
    }

    private static IGetAllBillingsUseCase CreateUseCase(User user, List<Billing> billings, RequestPaginationJson request)
    {
        var loggedUser = new LoggedUserBuilder().Get(user).Build();
        var readOnlyRepository = new BillingsReadOnlyRepositoryBuilder().GetAll(user, billings, request).Build();
        var mapper = MappingProfileBuilder.Build();

        var useCase = new GetAllBillingsUseCase(
            loggedUser,
            readOnlyRepository,
            mapper);

        return useCase;
    }
}
