using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using StudentMarks.Api.Models;

namespace StudentMarks.Api.Services;

public interface IPasswordService
{
    string Hash(string password);

    bool IsCorrect(
        string passwordHash,
        string password);

    string CreateTemporary();
}

// Everything about passwords is here.
public class PasswordService : IPasswordService
{
    // No 0, O, 1, l or I: easy to read wrong.
    private const string Letters =
        "abcdefghjkmnpqrstuvwxyz"
        + "ABCDEFGHJKLMNPQRSTUVWXYZ"
        + "23456789";

    // Built in to ASP.NET Core. It uses PBKDF2
    // with a different salt for every password.
    private readonly PasswordHasher<User> _hasher
        = new PasswordHasher<User>();

    public string Hash(string password)
    {
        return _hasher.HashPassword(
            new User(), password);
    }

    public bool IsCorrect(
        string passwordHash,
        string password)
    {
        PasswordVerificationResult result =
            _hasher.VerifyHashedPassword(
                new User(),
                passwordHash,
                password);

        return result !=
            PasswordVerificationResult.Failed;
    }

    // Random class is not safe for passwords.
    // Its numbers can be guessed.
    public string CreateTemporary()
    {
        return RandomNumberGenerator
            .GetString(Letters, 12);
    }
}
