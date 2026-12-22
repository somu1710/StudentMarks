using System.Security.Claims;
using StudentMarks.Api.Models;

namespace StudentMarks.Api.Services;

// Claims are facts about the user. They travel
// inside the cookie or the JWT.
public static class UserClaims
{
    public const string RollNumber = "rollNumber";

    public static ClaimsIdentity Create(
        User user,
        string scheme)
    {
        var claims = new List<Claim>();

        claims.Add(new Claim(
            ClaimTypes.Name, user.UserName));
        claims.Add(new Claim(
            ClaimTypes.Role, user.Role));

        if (user.RollNumber != null)
        {
            claims.Add(new Claim(
                RollNumber,
                user.RollNumber.Value.ToString()));
        }

        return new ClaimsIdentity(claims, scheme);
    }
}
