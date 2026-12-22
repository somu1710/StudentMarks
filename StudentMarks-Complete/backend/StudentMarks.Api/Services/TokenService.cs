using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using StudentMarks.Api.Models;

namespace StudentMarks.Api.Services;

// Values that the creator and the checker of
// the token must both know.
public class JwtSettings
{
    public const string Issuer = "StudentMarks.Api";
    public const string Audience =
        "StudentMarks.Clients";
    public const int ExpireMinutes = 30;

    public SymmetricSecurityKey Key { get; }

    public JwtSettings(byte[] key)
    {
        Key = new SymmetricSecurityKey(key);
    }
}

public interface ITokenService
{
    TokenResponse Create(User user);
}

// Creates a JWT for clients that are not a
// browser, such as Postman or a mobile app.
public class TokenService : ITokenService
{
    private readonly JwtSettings _settings;
    private readonly TimeProvider _clock;

    public TokenService(
        JwtSettings settings,
        TimeProvider clock)
    {
        _settings = settings;
        _clock = clock;
    }

    public TokenResponse Create(User user)
    {
        DateTime now =
            _clock.GetUtcNow().UtcDateTime;

        var details = new SecurityTokenDescriptor();

        details.Issuer = JwtSettings.Issuer;
        details.Audience = JwtSettings.Audience;
        details.IssuedAt = now;
        details.NotBefore = now;
        details.Expires = now.AddMinutes(
            JwtSettings.ExpireMinutes);
        details.Subject =
            UserClaims.Create(user, "Jwt");

        // The signature stops anyone from changing
        // the token. The data is NOT hidden, so
        // never put a secret inside a JWT.
        details.SigningCredentials =
            new SigningCredentials(
                _settings.Key,
                SecurityAlgorithms.HmacSha256);

        var response = new TokenResponse();

        response.Token = new JsonWebTokenHandler()
            .CreateToken(details);
        response.ExpiresAt = details.Expires.Value;

        return response;
    }
}
