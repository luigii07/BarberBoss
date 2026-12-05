using BarberBoss.Application.UseCases.Billings.Delete;
using BarberBoss.Domain.Entities;
using BarberBoss.Exception;
using BarberBoss.Exception.ExceptionBase;
using CommomUtilitiesTest.Entities;
using CommomUtilitiesTest.Repositories;
using CommomUtilitiesTest.Services;
using Shouldly;

namespace UseCases.Tests.Billings.Delete;

public class DeleteBillingUseCaseTest
{
    [Fact]
    public async Task Success()
    {
        var user = UserBuilder.Build();
        var billing = BillingBuilder.Build(user);

        var useCase = CreateUseCase(user, billing);

        var act = async () => await useCase.Execute(billing.Id.ToString());

        await act.ShouldNotThrowAsync();
    }

    [Fact]
    public async Task Error_Billing_Not_Found()
    {
        var user = UserBuilder.Build();
        var billing = BillingBuilder.Build(user);

        var useCase = CreateUseCase(user, billing);

        var act = async () => await useCase.Execute(Guid.NewGuid().ToString());

        var result = await act.ShouldThrowAsync<NotFoundException>();

        result.GetErrors().ShouldHaveSingleItem().ShouldBe(ResourceErrorMessages.BILLING_NOT_FOUND);
    }

    private static IDeleteBillingUseCase CreateUseCase(User user, Billing billing)
    {
        var readOnlyRepository = new BillingsReadOnlyRepositoryBuilder().GetById(user, billing).Build();
        var writeOnlyRepository = BillingsWriteOnlyRepositoryBuilder.Build();
        var loggedUser = new LoggedUserBuilder().Get(user).Build();
        var unitOfWork = UnitOfWorkBuilder.Build();

        var useCase = new DeleteBillingUseCase(
            readOnlyRepository,
            writeOnlyRepository,
            loggedUser,
            unitOfWork);

        return useCase;
    }
}
