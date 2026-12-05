using BarberBoss.Application.UseCases.Billings.GetById;
using BarberBoss.Domain.Entities;
using BarberBoss.Exception;
using BarberBoss.Exception.ExceptionBase;
using CommomUtilitiesTest.Entities;
using CommomUtilitiesTest.Mapper;
using CommomUtilitiesTest.Repositories;
using CommomUtilitiesTest.Services;
using Shouldly;

namespace UseCases.Tests.Billings.GetById;

public class GetByIdUseCaseTest
{
    [Fact]
    public async Task Success()
    {
        var user = UserBuilder.Build();

        var billing = BillingBuilder.Build(user);

        var useCase = CreateUseCase(user, billing);

        var result = await useCase.Execute(billing.Id.ToString());

        result.Id.ShouldBe(billing.Id);
    }

    [Fact]
    public async Task Error_Billing_Not_Found()
    {
        var user = UserBuilder.Build();

        var billing = BillingBuilder.Build(user);

        var useCase = CreateUseCase(user, billing);

        var act = async () => await useCase.Execute(billingId: Guid.NewGuid().ToString());

        var result = await act.ShouldThrowAsync<NotFoundException>();

        result.GetErrors().ShouldHaveSingleItem().ShouldBe(ResourceErrorMessages.BILLING_NOT_FOUND);
    }

    private static GetBillingByIdUseCase CreateUseCase(User user, Billing billing)
    {
        var readOnlyRepository = new BillingsReadOnlyRepositoryBuilder().GetById(user, billing).Build();
        var loggedUser = new LoggedUserBuilder().Get(user).Build();
        var mapper = MappingProfileBuilder.Build();

        var useCase = new GetBillingByIdUseCase(
            readOnlyRepository,
            loggedUser,
            mapper);

        return useCase;
    }
}
