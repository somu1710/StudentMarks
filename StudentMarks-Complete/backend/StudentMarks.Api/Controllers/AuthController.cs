using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentMarks.Api.Models;
using StudentMarks.Api.Services;

namespace StudentMarks.Api.Controllers;

[Route("api/auth")]
public class AuthController : ApiControllerBase
{
    private const string CookieScheme =
        CookieAuthenticationDefaults
            .AuthenticationScheme;

    private readonly IAuthService _auth;
    private readonly ITokenService _tokens;

    public AuthController(
        IAuthService auth,
        ITokenService tokens)
    {
        _auth = auth;
        _tokens = tokens;
    }

    // POST api/auth/login
    // For the browser: gives a cookie.
    [HttpPost("login")]
    public async Task<ActionResult<UserResponse>>
        Login(LoginRequest request)
    {
        ServiceResult<User> result =
            await _auth.CheckLoginAsync(
                request.UserName,
                request.Password);

        if (!result.Success)
        {
            return Error(result);
        }

        User user = result.Value!;

        await HttpContext.SignInAsync(
            CookieScheme,
            new ClaimsPrincipal(UserClaims.Create(
                user, CookieScheme)));

        var response = new UserResponse();

        response.UserName = user.UserName;
        response.Role = user.Role;
        response.RollNumber = user.RollNumber;

        return Ok(response);
    }

    // POST api/auth/token
    // For a mobile app or Postman: gives a JWT.
    [HttpPost("token")]
    public async Task<ActionResult<TokenResponse>>
        CreateToken(LoginRequest request)
    {
        ServiceResult<User> result =
            await _auth.CheckLoginAsync(
                request.UserName,
                request.Password);

        if (!result.Success)
        {
            return Error(result);
        }

        return Ok(_tokens.Create(result.Value!));
    }

    // POST api/auth/logout
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieScheme);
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

        response.UserName = UserName;
        response.Role =
            User.FindFirstValue(ClaimTypes.Role)
            ?? "";

        string? roll = User.FindFirstValue(
            UserClaims.RollNumber);

        if (roll != null)
        {
            response.RollNumber = int.Parse(roll);
        }

        return Ok(response);
    }

    // PUT api/auth/password
    // The user name comes from the login, so a
    // user can change only their own password.
    [Authorize]
    [HttpPut("password")]
    public async Task<IActionResult> ChangePassword(
        ChangePasswordRequest request)
    {
        ServiceResult<bool> result =
            await _auth.ChangePasswordAsync(
                UserName,
                request.CurrentPassword,
                request.NewPassword);

        if (!result.Success)
        {
            return Error(result);
        }

        return NoContent();
    }
}
