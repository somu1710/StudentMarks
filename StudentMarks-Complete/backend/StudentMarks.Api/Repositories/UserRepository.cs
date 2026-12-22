using Microsoft.Data.SqlClient;
using StudentMarks.Api.Models;

namespace StudentMarks.Api.Repositories;

// Reads and writes dbo.Users.
public class UserRepository
    : SqlRepository, IUserRepository
{
    public UserRepository(IConfiguration config)
        : base(config)
    {
    }

    public async Task<User?> GetAsync(
        string userName)
    {
        const string sql = @"
            SELECT UserName, PasswordHash,
                   Role, RollNumber,
                   FailedCount, LockedUntil
            FROM dbo.Users
            WHERE UserName = @UserName";

        await using var connection =
            CreateConnection();
        await using var command =
            new SqlCommand(sql, connection);

        AddText(command, "@UserName", userName);

        await connection.OpenAsync();

        await using var reader =
            await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
        {
            return null;
        }

        var user = new User();

        user.UserName = GetText(reader, "UserName");
        user.PasswordHash =
            GetText(reader, "PasswordHash");
        user.Role = GetText(reader, "Role");
        user.RollNumber =
            GetIntOrNull(reader, "RollNumber");
        user.FailedCount =
            GetInt(reader, "FailedCount");

        if (!reader.IsDBNull(
            reader.GetOrdinal("LockedUntil")))
        {
            user.LockedUntil =
                GetUtcTime(reader, "LockedUntil");
        }

        return user;
    }

    public async Task AddFailureAsync(
        string userName,
        int maxAttempts,
        DateTime lockUntil)
    {
        // SQL adds the 1, not C#. So two wrong
        // logins at the same time count as two.
        const string sql = @"
            UPDATE dbo.Users
            SET LockedUntil =
                    CASE
                        WHEN FailedCount + 1
                             >= @MaxAttempts
                        THEN @LockUntil
                        ELSE LockedUntil
                    END,
                FailedCount =
                    CASE
                        WHEN FailedCount + 1
                             >= @MaxAttempts
                        THEN 0
                        ELSE FailedCount + 1
                    END
            WHERE UserName = @UserName";

        await using var connection =
            CreateConnection();
        await using var command =
            new SqlCommand(sql, connection);

        AddInt(command, "@MaxAttempts", maxAttempts);
        AddTime(command, "@LockUntil", lockUntil);
        AddText(command, "@UserName", userName);

        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();
    }

    public async Task ClearFailuresAsync(
        string userName)
    {
        const string sql = @"
            UPDATE dbo.Users
            SET FailedCount = 0,
                LockedUntil = NULL
            WHERE UserName = @UserName";

        await using var connection =
            CreateConnection();
        await using var command =
            new SqlCommand(sql, connection);

        AddText(command, "@UserName", userName);

        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();
    }

    public async Task UpdatePasswordAsync(
        string userName,
        string passwordHash)
    {
        const string sql = @"
            UPDATE dbo.Users
            SET PasswordHash = @PasswordHash
            WHERE UserName = @UserName";

        await using var connection =
            CreateConnection();
        await using var command =
            new SqlCommand(sql, connection);

        AddText(command,
            "@PasswordHash", passwordHash);
        AddText(command, "@UserName", userName);

        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();
    }
}
