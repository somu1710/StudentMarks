using System.Data;
using Microsoft.Data.SqlClient;
using StudentMarks.Api.Models;

namespace StudentMarks.Api.Repositories;

public class UserRepository : IUserRepository
{
    private readonly string _connectionString;

    public UserRepository(IConfiguration config)
    {
        string? value = config
            .GetConnectionString("StudentMarksDb");

        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException(
                "Connection string is missing.");
        }

        _connectionString = value;
    }

    public async Task<User?> GetByUserNameAsync(
        string userName)
    {
        const string sql = @"
            SELECT UserName, PasswordHash,
                   Role, RollNumber
            FROM dbo.Users
            WHERE UserName = @UserName";

        await using var connection =
            new SqlConnection(_connectionString);

        await using var command =
            new SqlCommand(sql, connection);

        command.Parameters
            .Add("@UserName",
                SqlDbType.NVarChar, 50)
            .Value = userName;

        await connection.OpenAsync();

        await using var reader =
            await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
        {
            return null;
        }

        var user = new User();

        // Same order as the SELECT above.
        user.UserName = reader.GetString(0);
        user.PasswordHash = reader.GetString(1);
        user.Role = reader.GetString(2);

        // RollNumber is NULL for a teacher.
        if (!reader.IsDBNull(3))
        {
            user.RollNumber = reader.GetInt32(3);
        }

        return user;
    }
}
