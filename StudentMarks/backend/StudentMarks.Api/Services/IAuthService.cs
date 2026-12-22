using StudentMarks.Api.Models;

namespace StudentMarks.Api.Services;

public interface IAuthService
{
    // Returns null when the user name
    // or the password is wrong.
    Task<User?> CheckLoginAsync(
        string userName,
        string password);
}
