using BarberBoss.Application.UseCases.Billings.Update;
using BarberBoss.Domain.Entities;
using BarberBoss.Domain.Enums;
using BarberBoss.Exception;
using BarberBoss.Exception.ExceptionBase;
using CommomUtilitiesTest.Entities;
using CommomUtilitiesTest.Mapper;
using CommomUtilitiesTest.Repositories;
using CommomUtilitiesTest.Requests;
using CommomUtilitiesTest.Services;
using Shouldly;

namespace UseCases.Tests.Billings.Update;

public class UpdateBillingUseCaseTest
{
    [Fact]
    public async Task Success()
    {
        var user = UserBuilder.Build();
        var billing = BillingBuilder.Build(user);
        var request = RequestBillingJsonBuilder.Build();

        var useCase = CreateUseCase(user, billing);

        var act = async () => await useCase.Execute(billing.Id.ToString(), request);

        await act.ShouldNotThrowAsync();

        billing.Date.ShouldBe(request.Date);
        billing.BarberName.ShouldBe(request.BarberName);
        billing.ClientName.ShouldBe(request.ClientName);
        billing.ServiceName.ShouldBe(request.ServiceName);
        billing.Amount.ShouldBe(request.Amount);
        billing.PaymentMethod.ShouldBe((PaymentMethod)request.PaymentMethod);
        billing.Status.ShouldBe((Status)request.Status);
        billing.Notes.ShouldBe(request.Notes);
    }

    [Fact]
    public async Task Error_Billing_Not_Found()
    {
        var user = UserBuilder.Build();
        var billing = BillingBuilder.Build(user);
        var request = RequestBillingJsonBuilder.Build();

        var useCase = CreateUseCase(user, billing);

        var act = async () => await useCase.Execute(Guid.NewGuid().ToString(), request);

        var result = await act.ShouldThrowAsync<NotFoundException>();

        result.GetErrors().ShouldHaveSingleItem().ShouldBe(ResourceErrorMessages.BILLING_NOT_FOUND);
    }

    private static IUpdateBillingUseCase CreateUseCase(User user, Billing billing)
    {
        var updateOnlyRepository = new BillingsUpdateOnlyRepositoryBuilder().GetById(user, billing).Build();
        var loggedUser = new LoggedUserBuilder().Get(user).Build();
        var unitOfWork = UnitOfWorkBuilder.Build();
        var mapper = MappingProfileBuilder.Build();

        var useCase = new UpdateBillingUseCase(
            updateOnlyRepository,
            loggedUser,
            unitOfWork,
            mapper);

        return useCase;
    }
}
