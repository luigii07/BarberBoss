using BarberBoss.Domain.Entities;
using BarberBoss.Domain.Enums;
using Bogus;

namespace CommomUtilitiesTest.Entities;

public class UserBuilder
{
    public static User Build(string role = Roles.TEAM_MEMBER)
    {
        var user = new Faker<User>()
            .RuleFor(user => user.Id, faker => Guid.NewGuid())
            .RuleFor(user => user.Name, faker => faker.Person.FirstName)
            .RuleFor(user => user.Email, (faker, user) => faker.Internet.Email(user.Name))
            .RuleFor(u => u.Password, (faker, user) => faker.Internet.Password(length: 6))
            .RuleFor(u => u.Role, _ => role);

        return user;
    }
}
