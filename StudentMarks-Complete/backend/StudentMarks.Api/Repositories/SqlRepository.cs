using System.Data;
using Microsoft.Data.SqlClient;

namespace StudentMarks.Api.Repositories;

// Parent of all repositories. It holds the code
// that every repository needs, so we write it
// only once.
public abstract class SqlRepository
{
    private readonly string _connectionString;

    protected SqlRepository(IConfiguration config)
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

    protected SqlConnection CreateConnection()
    {
        return new SqlConnection(_connectionString);
    }

    protected static void AddInt(
        SqlCommand command,
        string name,
        int? value)
    {
        Add(command, name, SqlDbType.Int, value);
    }

    protected static void AddDecimal(
        SqlCommand command,
        string name,
        decimal value)
    {
        Add(command, name, SqlDbType.Decimal, value);
    }

    protected static void AddTime(
        SqlCommand command,
        string name,
        DateTime value)
    {
        Add(command, name,
            SqlDbType.DateTime2, value);
    }

    protected static void AddText(
        SqlCommand command,
        string name,
        string? value)
    {
        Add(command, name,
            SqlDbType.NVarChar, value);
    }

    protected static int GetInt(
        SqlDataReader reader,
        string column)
    {
        return reader.GetInt32(
            reader.GetOrdinal(column));
    }

    protected static int? GetIntOrNull(
        SqlDataReader reader,
        string column)
    {
        int index = reader.GetOrdinal(column);

        if (reader.IsDBNull(index))
        {
            return null;
        }

        return reader.GetInt32(index);
    }

    protected static decimal GetDecimal(
        SqlDataReader reader,
        string column)
    {
        return reader.GetDecimal(
            reader.GetOrdinal(column));
    }

    protected static string GetText(
        SqlDataReader reader,
        string column)
    {
        return reader.GetString(
            reader.GetOrdinal(column));
    }

    // SQL Server does not store "this is UTC",
    // so we add it when we read the value.
    protected static DateTime GetUtcTime(
        SqlDataReader reader,
        string column)
    {
        DateTime value = reader.GetDateTime(
            reader.GetOrdinal(column));

        return DateTime.SpecifyKind(
            value, DateTimeKind.Utc);
    }

    // Values always go as parameters. We never
    // join them into the SQL text. This prevents
    // SQL injection.
    private static void Add(
        SqlCommand command,
        string name,
        SqlDbType type,
        object? value)
    {
        SqlParameter parameter =
            command.Parameters.Add(name, type);

        if (value == null)
        {
            // C# null must be sent as DBNull.
            parameter.Value = DBNull.Value;
        }
        else
        {
            parameter.Value = value;
        }
    }
}
