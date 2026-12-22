using StudentMarks.Api.Models;

namespace StudentMarks.Api.Repositories;

public interface IUserRepository
{
    Task<User?> GetByUserNameAsync(
        string userName);
}
