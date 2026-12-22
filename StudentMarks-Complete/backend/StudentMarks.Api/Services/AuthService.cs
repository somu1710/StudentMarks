using StudentMarks.Api.Models;
using StudentMarks.Api.Repositories;

namespace StudentMarks.Api.Services;

// Login rules: password check, account lock
// and password change.
public class AuthService : IAuthService
{
    public const int MaxAttempts = 5;
    public const int LockMinutes = 15;

    private readonly IUserRepository _users;
    private readonly IPasswordService _passwords;
    private readonly TimeProvider _clock;
    private readonly ILogger<AuthService> _logger;

    // TimeProvider instead of DateTime.UtcNow:
    // a unit test can move the clock.
    public AuthService(
        IUserRepository users,
        IPasswordService passwords,
        TimeProvider clock,
        ILogger<AuthService> logger)
    {
        _users = users;
        _passwords = passwords;
        _clock = clock;
        _logger = logger;
    }

    public async Task<ServiceResult<User>>
        CheckLoginAsync(
            string userName,
            string password)
    {
        User? user =
            await _users.GetAsync(userName.Trim());

        if (user == null)
        {
            return WrongLogin();
        }

        DateTime now =
            _clock.GetUtcNow().UtcDateTime;

        if (user.LockedUntil != null
            && user.LockedUntil > now)
        {
            return ServiceResult<User>.Fail(
                ErrorType.Locked,
                "Too many wrong passwords. Try "
                + "again after "
                + LockMinutes + " minutes.");
        }

        if (!_passwords.IsCorrect(
            user.PasswordHash, password))
        {
            await _users.AddFailureAsync(
                user.UserName,
                MaxAttempts,
                now.AddMinutes(LockMinutes));

            // Never write the password in the log.
            _logger.LogWarning(
                "Wrong password for {UserName}",
                user.UserName);

            return WrongLogin();
        }

        if (user.FailedCount > 0
            || user.LockedUntil != null)
        {
            await _users.ClearFailuresAsync(
                user.UserName);
        }

        return ServiceResult<User>.Ok(user);
    }

    public async Task<ServiceResult<bool>>
        ChangePasswordAsync(
            string userName,
            string currentPassword,
            string newPassword)
    {
        User? user = await _users.GetAsync(userName);

        if (user == null
            || !_passwords.IsCorrect(
                user.PasswordHash,
                currentPassword))
        {
            return ServiceResult<bool>.Fail(
                ErrorType.Invalid,
                "The current password is wrong.");
        }

        if (newPassword == currentPassword)
        {
            return ServiceResult<bool>.Fail(
                ErrorType.Invalid,
                "The new password must be "
                + "different.");
        }

        await _users.UpdatePasswordAsync(
            user.UserName,
            _passwords.Hash(newPassword));

        _logger.LogInformation(
            "Password changed for {UserName}",
            user.UserName);

        return ServiceResult<bool>.Ok(true);
    }

    // Same message for both cases, so nobody can
    // find out which user names exist.
    private static ServiceResult<User> WrongLogin()
    {
        return ServiceResult<User>.Fail(
            ErrorType.WrongLogin,
            "Wrong user name or password.");
    }
}
