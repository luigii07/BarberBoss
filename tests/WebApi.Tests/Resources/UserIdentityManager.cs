using BarberBoss.Domain.Entities;

namespace WebApi.Tests.Resources;

public class UserIdentityManager(User user, string password, string token)
{
    private readonly Guid _id = user.Id;
    private readonly string _name = user.Name;
    private readonly string _email = user.Email;
    private readonly string _password = password;
    private readonly string _token = token;

    public Guid GetId() => _id;
    public string GetName() => _name;
    public string GetEmail() => _email;
    public string GetPassword() => _password;
    public string GetToken() => _token;
}
