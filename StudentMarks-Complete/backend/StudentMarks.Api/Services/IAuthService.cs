using StudentMarks.Api.Models;

namespace StudentMarks.Api.Services;

public interface IAuthService
{
    Task<ServiceResult<User>> CheckLoginAsync(
        string userName,
        string password);

    Task<ServiceResult<bool>> ChangePasswordAsync(
        string userName,
        string currentPassword,
        string newPassword);
}
