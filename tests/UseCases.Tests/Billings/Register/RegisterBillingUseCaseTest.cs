using BarberBoss.Application.UseCases.Billings.Register;
using BarberBoss.Domain.Entities;
using CommomUtilitiesTest.Entities;
using CommomUtilitiesTest.Mapper;
using CommomUtilitiesTest.Repositories;
using CommomUtilitiesTest.Requests;
using CommomUtilitiesTest.Services;
using Shouldly;

namespace UseCases.Tests.Billings.Register;

public class RegisterBillingUseCaseTest
{
    [Fact]
    public async Task Success()
    {
        var user = UserBuilder.Build();

        var request = RequestBillingJsonBuilder.Build();

        var useCase = CreateUseCase(user);

        var result = await useCase.Execute(request);

        result.ShouldNotBeNull();
        result.ServiceName.ShouldBe(request.ServiceName);
        result.Amount.ShouldBe(request.Amount);
    }

    private static IRegisterBillingUseCase CreateUseCase(User user)
    {
        var writeOnlyRepository = BillingsWriteOnlyRepositoryBuilder.Build();
        var loggedUser = new LoggedUserBuilder().Get(user).Build();
        var unitOfWork = UnitOfWorkBuilder.Build();
        var mapper = MappingProfileBuilder.Build();

        var useCase = new RegisterBillingUseCase(
            writeOnlyRepository,
            loggedUser,
            unitOfWork,
            mapper);

        return useCase;
    }
}
