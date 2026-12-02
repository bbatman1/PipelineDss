using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.IdentityModel.Tokens;
namespace PipelineDss.WebApi.Services;
public class TokenService
{
    public SymmetricSecurityKey Key { get; } = new(RandomNumberGenerator.GetBytes(32));
    public string Create(string role)
    {
        var claims = new[] { new Claim(ClaimTypes.Name, "demo-" + role), new Claim(ClaimTypes.Role, role) };
        var token = new JwtSecurityToken("PipelineDss", "PipelineDss.Client", claims,
            expires: DateTime.UtcNow.AddMinutes(60),
            signingCredentials: new SigningCredentials(Key, SecurityAlgorithms.HmacSha256));
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
