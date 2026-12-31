using Harbor;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;

[ApiController, Route("api/users"), Authorize(Policy = "Manage")]
public class UsersController(IUserService service) : ControllerBase
{
    [HttpGet] public Task<List<Member>> All() => service.All();
    [HttpGet("{id}")] public async Task<ActionResult<Member>> Get(string id) => await service.Find(id) is Member m ? Ok(m) : NotFound();
    [HttpPost]
    public async Task<IActionResult> Create(Input input)
    {
        var m = await service.Save(input); return CreatedAtAction(nameof(Get), new { id = m.Id }, m);
    }
    [HttpPut("{id}")] public Task<Member> Update(string id, Input input) => service.Save(input, id, User.Identity!.Name);
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        await service.Delete(id, User.Identity!.Name!); return NoContent();
    }
}

