using BarberBoss.Domain.Entities;
using BarberBoss.Domain.Enums;
using BarberBoss.Domain.Security.Cryptography;
using BarberBoss.Domain.Security.Token;
using BarberBoss.Infrastructure.DataAccess;
using CommomUtilitiesTest.Entities;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WebApi.Tests.Resources;

namespace WebApi.Tests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    public UserIdentityManager User_Team_Member { get; private set; } = default!;
    public UserIdentityManager User_Admin { get; private set; } = default!;
    public BillingIdentityManager Billing_Team_Member { get; private set; } = default!;
    public BillingIdentityManager Billing_Admin { get; private set; } = default!;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Test")
            .ConfigureServices(services =>
            {
                var provider = services.AddEntityFrameworkInMemoryDatabase().BuildServiceProvider();

                services.AddDbContext<MySqlDbContext>(config =>
                {
                    config.UseInMemoryDatabase("InMemoryDbForTesting");
                    config.UseInternalServiceProvider(provider);
                });

                var scope = services.BuildServiceProvider().CreateScope();

                var dbContext = scope.ServiceProvider.GetRequiredService<MySqlDbContext>();
                var passwordEncrypter = scope.ServiceProvider.GetRequiredService<IPasswordEncrypter>();
                var tokenGenerator = scope.ServiceProvider.GetRequiredService<IAccessTokenGenerator>();

                StartDatabase(dbContext, passwordEncrypter, tokenGenerator);
            });
    }

    private void StartDatabase(
        MySqlDbContext dbContext,
        IPasswordEncrypter passwordEncrypter,
        IAccessTokenGenerator tokenGenerator)
    {
        var user = AddUserTeamMember(dbContext, passwordEncrypter, tokenGenerator);
        var userAdmin = AddUserTeamAdmin(dbContext, passwordEncrypter, tokenGenerator);

        var billingTeamMember = AddBillings(dbContext, user);
        var billingAdmin = AddBillings(dbContext, userAdmin);

        Billing_Team_Member = new BillingIdentityManager(billingTeamMember);
        Billing_Admin = new BillingIdentityManager(billingAdmin);
    }

    private User AddUserTeamMember(
        MySqlDbContext dbContext,
        IPasswordEncrypter passwordEncrypter,
        IAccessTokenGenerator tokenGenerator)
    {
        var user = UserBuilder.Build();

        var password = user.Password;

        user.Password = passwordEncrypter.Encrypt(password);

        var token = tokenGenerator.Generate(user);

        User_Team_Member = new UserIdentityManager(user, password, token);

        dbContext.Users.Add(user);
        dbContext.SaveChanges();
    
        return user;
    }

    private User AddUserTeamAdmin(
        MySqlDbContext dbContext,
        IPasswordEncrypter passwordEncrypter,
        IAccessTokenGenerator tokenGenerator)
    {
        var user = UserBuilder.Build(Roles.ADMIN);

        var password = user.Password;

        user.Password = passwordEncrypter.Encrypt(password);

        var token = tokenGenerator.Generate(user);

        User_Admin = new UserIdentityManager(user, password, token);

        dbContext.Users.Add(user);
        dbContext.SaveChanges();

        return user;
    }

    private Billing AddBillings(
        MySqlDbContext dbContext,
        User user)
    {
        var billing = BillingBuilder.Build(user);

        dbContext.Billings.Add(billing);
        dbContext.SaveChanges();

        return billing;
    }
}
