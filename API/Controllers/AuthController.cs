using Harbor;
using Microsoft.AspNetCore.Mvc;
[ApiController, Route("api/auth")]
public class AuthController(IAuthService auth, IUserService users) : ControllerBase
{
    const string Cookie = "__Host-harbor-products";
    [HttpPost("register")]
    public async Task<IActionResult> Register(Input input)
    {
        await users.Save(input with { Role = "Member" }); return NoContent();
    }
    IActionResult Respond(Session? s)
    {
        if (s == null) return Unauthorized();
        Response.Cookies.Append(Cookie, s.Ticket, new() { HttpOnly = true, Secure = true, SameSite = SameSiteMode.Strict, Path = "/", Expires = s.End });
        return Ok(new { token = s.Token, user = s.User });
    }
    [HttpPost("login")] public async Task<IActionResult> Login(Credentials input) => Respond(await auth.Login(input));
    [HttpPost("refresh")] public async Task<IActionResult> Refresh() => Request.Headers["X-Harbor"] == "1" && Request.Cookies[Cookie] is string ticket ? Respond(await auth.Refresh(ticket)) : Unauthorized();
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        if (Request.Headers["X-Harbor"] != "1") return Unauthorized();
        if (Request.Cookies[Cookie] is string ticket) await auth.Logout(ticket);
        Response.Cookies.Delete(Cookie, new() { Secure = true, Path = "/" }); return NoContent();
    }
}
