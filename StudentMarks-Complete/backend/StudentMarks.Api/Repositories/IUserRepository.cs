using StudentMarks.Api.Models;

namespace StudentMarks.Api.Repositories;

public interface IUserRepository
{
    Task<User?> GetAsync(string userName);

    // Adds 1 to the wrong password count.
    // At maxAttempts, locks the account.
    Task AddFailureAsync(
        string userName,
        int maxAttempts,
        DateTime lockUntil);

    Task ClearFailuresAsync(string userName);

    Task UpdatePasswordAsync(
        string userName,
        string passwordHash);
}
