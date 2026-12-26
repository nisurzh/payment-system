using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using PaymentSystem.Models;
namespace PaymentSystem.Auth;
public sealed class TokenService(string key)
{
    public const string Issuer = "PaymentSystem";
    public const string Audience = "PaymentSystemClient";
    public string Issue(AppUser user) => new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(
        Issuer, Audience, new[] { new Claim("sub", user.Id.ToString()), new Claim("role", user.Role) },
        expires: DateTime.UtcNow.AddHours(1), signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)), SecurityAlgorithms.HmacSha256)));
}
