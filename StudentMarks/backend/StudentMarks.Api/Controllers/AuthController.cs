using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentMarks.Api.Models;
using StudentMarks.Api.Services;

namespace StudentMarks.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    // Name of our own claim in the login cookie.
    public const string RollNumberClaim =
        "rollNumber";

    private readonly IAuthService _service;

    public AuthController(IAuthService service)
    {
        _service = service;
    }

    // POST api/auth/login
    [HttpPost("login")]
    public async Task<ActionResult<UserResponse>>
        Login(LoginRequest request)
    {
        User? user = await _service.CheckLoginAsync(
            request.UserName,
            request.Password);

        if (user == null)
        {
            // Same message for both cases, so nobody
            // can find out which user names exist.
            return Problem(
                statusCode: 401,
                title: "Login failed",
                detail: "Wrong user name "
                    + "or password.");
        }

        // Claims are facts about the user. They are
        // stored in the encrypted cookie.
        var claims = new List<Claim>();

        claims.Add(new Claim(
            ClaimTypes.Name, user.UserName));
        claims.Add(new Claim(
            ClaimTypes.Role, user.Role));

        if (user.RollNumber != null)
        {
            claims.Add(new Claim(
                RollNumberClaim,
                user.RollNumber.Value.ToString()));
        }

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults
                .AuthenticationScheme);

        await HttpContext.SignInAsync(
            new ClaimsPrincipal(identity));

        var response = new UserResponse();

        response.UserName = user.UserName;
        response.Role = user.Role;
        response.RollNumber = user.RollNumber;

        return Ok(response);
    }

    // POST api/auth/logout
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return NoContent();
    }

    // GET api/auth/me
    // React calls this on page load to know
    // if the user is already logged in.
    [Authorize]
    [HttpGet("me")]
    public ActionResult<UserResponse> Me()
    {
        var response = new UserResponse();

        response.UserName =
            User.FindFirstValue(ClaimTypes.Name)
            ?? "";
        response.Role =
            User.FindFirstValue(ClaimTypes.Role)
            ?? "";

        string? roll =
            User.FindFirstValue(RollNumberClaim);

        if (roll != null)
        {
            response.RollNumber = int.Parse(roll);
        }

        return Ok(response);
    }
}
