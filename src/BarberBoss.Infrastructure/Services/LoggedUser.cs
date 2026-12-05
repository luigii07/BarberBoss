using BarberBoss.Domain.Entities;
using BarberBoss.Domain.Security.Token;
using BarberBoss.Domain.Service;
using BarberBoss.Infrastructure.DataAccess;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace BarberBoss.Infrastructure.Services;

public class LoggedUser(ITokenProvider tokenProvider, MySqlDbContext dbContext) : ILoggedUser
{
    private readonly ITokenProvider _tokenProvider = tokenProvider;
    private readonly MySqlDbContext _dbContext = dbContext;

    public async Task<User> Get()
    {
        var token = _tokenProvider.GetToken();

        var tokenHandler = new JwtSecurityTokenHandler();

        var jwtToken = tokenHandler.ReadJwtToken(token);

        var userId = jwtToken.Claims.First(claim => claim.Type == ClaimTypes.Sid).Value;

        return await _dbContext.Users.AsNoTracking().FirstAsync(user => user.Id == Guid.Parse(userId));
    }
}
