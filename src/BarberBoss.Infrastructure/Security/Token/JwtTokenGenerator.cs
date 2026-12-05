using BarberBoss.Domain.Entities;
using BarberBoss.Domain.Security.Token;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BarberBoss.Infrastructure.Security.Token;

public class JwtTokenGenerator(string signingKey, int expirationTimeMinutes) : IAccessTokenGenerator
{
    private readonly string _signingKey = signingKey;
    private readonly int _expirationTimeMinutes = expirationTimeMinutes;

    public string Generate(User user)
    {
        var claims = new List<Claim>()
        {
            new (ClaimTypes.Name, user.Name),
            new (ClaimTypes.Sid, user.Id.ToString()),
            new (ClaimTypes.Role, user.Role)
        };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Expires = DateTime.UtcNow.AddMinutes(_expirationTimeMinutes),
            SigningCredentials = new SigningCredentials(SecurityKey(), SecurityAlgorithms.HmacSha256Signature),
            Subject = new ClaimsIdentity(claims)
        };

        var tokenHandler = new JwtSecurityTokenHandler();

        var securityToken = tokenHandler.CreateToken(tokenDescriptor);

        return tokenHandler.WriteToken(securityToken);
    }

    private SymmetricSecurityKey SecurityKey()
    {
        var key = Encoding.UTF8.GetBytes(_signingKey);
    
        return new SymmetricSecurityKey(key);
    }
}
