using BarberBoss.Application.UseCases.Billings.Reports;
using BarberBoss.Domain.Entities;
using CommomUtilitiesTest.Entities;
using CommomUtilitiesTest.Repositories;
using CommomUtilitiesTest.Services;
using Shouldly;

namespace UseCases.Tests.Billings.Reports;

public class GenerateBillingsReportExcelUseCaseTest
{
    [Fact]
    public async Task Success()
    {
        var loggedUser = UserBuilder.Build();

        var billings = BillingBuilder.Collection(loggedUser);

        var useCase = CreateUseCase(loggedUser, billings);

        var result = await useCase.Execute(DateOnly.FromDateTime(DateTime.Today));

        result.ShouldNotBeNull();
    }

    [Fact]
    public async Task Success_Empty()
    {
        var loggedUser = UserBuilder.Build();

        var useCase = CreateUseCase(loggedUser, []);

        var result = await useCase.Execute(DateOnly.FromDateTime(DateTime.Today));

        result.ShouldBeEmpty();
    }

    private static IGenerateBillingsReportExcelUseCase CreateUseCase(User user, List<Billing> billings)
    {
        var readOnlyRepository = new BillingsReadOnlyRepositoryBuilder().FilterByMonth(user, billings).Build();
        var loggedUser = new LoggedUserBuilder().Get(user).Build();

        var useCase = new GenerateBillingsReportExcelUseCase(
            readOnlyRepository,
            loggedUser);

        return useCase;
    }
}
