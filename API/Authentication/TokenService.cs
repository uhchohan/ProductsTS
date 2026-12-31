using Harbor;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
public class TokenService(SymmetricSecurityKey key, IDataProtectionProvider protection) : ITokenService
{
    readonly ITimeLimitedDataProtector tickets = protection.CreateProtector("Harbor.Products.Refresh").ToTimeLimitedDataProtector();
    public Session Issue(Member a, string stamp, DateTimeOffset end)
    {
        var jwt = new JwtSecurityToken("Harbor", "HarborWeb", new[] { new Claim("sub", a.Id), new Claim("role", a.Role), new Claim("stamp", stamp) }, expires: DateTime.UtcNow.AddMinutes(10), signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        return new(new JwtSecurityTokenHandler().WriteToken(jwt), a, tickets.Protect(a.Id + "|" + stamp, end), end);
    }
    public (string Id, string Stamp, DateTimeOffset End)? Read(string cookie)
    {
        try { var parts = tickets.Unprotect(cookie, out var end).Split('|'); return (parts[0], parts[1], end); }
        catch (CryptographicException) { return null; }
    }
}
