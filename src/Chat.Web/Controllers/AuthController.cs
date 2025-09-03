using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Chat.Web.Controllers;

[Route("api/auth")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly UserManager<IdentityUser> _users;
    private readonly SignInManager<IdentityUser> _signIn;

    public AuthController(UserManager<IdentityUser> users, SignInManager<IdentityUser> signIn) { _users = users; _signIn = signIn; }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var user = await _users.FindByNameAsync(dto.Username);
        if (user == null) return Unauthorized();
        var result = await _signIn.PasswordSignInAsync(user, dto.Password, true, lockoutOnFailure: false);
        return result.Succeeded ? Ok() : Unauthorized();
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout() { await _signIn.SignOutAsync(); return Ok(); }

    public record LoginDto(string Username, string Password);
}
