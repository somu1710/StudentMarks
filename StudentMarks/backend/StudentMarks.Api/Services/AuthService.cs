using Microsoft.AspNetCore.Identity;
using StudentMarks.Api.Models;
using StudentMarks.Api.Repositories;

namespace StudentMarks.Api.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _repository;

    // Built in to ASP.NET Core. It uses PBKDF2
    // with a different salt for every password.
    private readonly PasswordHasher<User> _hasher
        = new PasswordHasher<User>();

    public AuthService(IUserRepository repository)
    {
        _repository = repository;
    }

    public async Task<User?> CheckLoginAsync(
        string userName,
        string password)
    {
        User? user = await _repository
            .GetByUserNameAsync(userName.Trim());

        if (user == null)
        {
            return null;
        }

        // The hash cannot be turned back into the
        // password. We hash what the user typed
        // and compare the two.
        PasswordVerificationResult result =
            _hasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                password);

        if (result ==
            PasswordVerificationResult.Failed)
        {
            return null;
        }

        return user;
    }
}
