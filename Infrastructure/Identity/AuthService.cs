using Harbor;
using Microsoft.AspNetCore.Identity;
public class AuthService(UserManager<Account> users, SignInManager<Account> signIn, ITokenService tokens) : IAuthService
{
    public async Task<Session?> Login(Credentials input)
    {
        var a = await users.FindByEmailAsync(input.Email.Trim());
        if (a == null || !(await signIn.CheckPasswordSignInAsync(a, input.Password, true)).Succeeded) return null;
        return await Rotate(a, DateTimeOffset.UtcNow.AddDays(7));
    }
    async Task<Session?> Rotate(Account a, DateTimeOffset end)
    {
        if (!(await users.UpdateSecurityStampAsync(a)).Succeeded) return null;
        return tokens.Issue(a.ToMember(), a.SecurityStamp!, end);
    }
    async Task<(Account Account, DateTimeOffset End)?> Validate(string cookie)
    {
        if (tokens.Read(cookie) is not { } t) return null;
        var a = await users.FindByIdAsync(t.Id);
        if (a == null || a.SecurityStamp != t.Stamp) return null;
        return (a, t.End);
    }
    public async Task<Session?> Refresh(string cookie) => await Validate(cookie) is { } v ? await Rotate(v.Account, v.End) : null;
    public async Task Logout(string cookie) { if (await Validate(cookie) is { } v) await users.UpdateSecurityStampAsync(v.Account); }
}
