using System.Data;
using Microsoft.Data.SqlClient;
using StudentMarks.Api.Models;

namespace StudentMarks.Api.Repositories;

// Only this class reads and writes dbo.Students.
public class StudentRepository : IStudentRepository
{
    private readonly string _connectionString;

    public StudentRepository(IConfiguration config)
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

    public async Task<Student?> GetByRollNumberAsync(
        int rollNumber)
    {
        const string sql = @"
            SELECT RollNumber, Name, Age, Standard,
                   School, City, BloodGroup,
                   StudyGroup, Attendance,
                   Tamil, English, Maths,
                   Physics, Chemistry,
                   ComputerScience, Biology
            FROM dbo.Students
            WHERE RollNumber = @RollNumber";

        await using var connection =
            new SqlConnection(_connectionString);

        await using var command =
            new SqlCommand(sql, connection);

        // Parameter, not string joining:
        // this prevents SQL injection.
        AddInt(command, "@RollNumber", rollNumber);

        await connection.OpenAsync();

        await using var reader =
            await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
        {
            return null;
        }

        var student = new Student();

        student.RollNumber =
            GetInt(reader, "RollNumber");
        student.Name = GetText(reader, "Name");
        student.Age = GetInt(reader, "Age");
        student.Standard = GetInt(reader, "Standard");
        student.School = GetText(reader, "School");
        student.City = GetText(reader, "City");
        student.BloodGroup =
            GetText(reader, "BloodGroup");
        student.StudyGroup =
            GetText(reader, "StudyGroup");
        student.Attendance = reader.GetDecimal(
            reader.GetOrdinal("Attendance"));

        student.Tamil = GetInt(reader, "Tamil");
        student.English = GetInt(reader, "English");
        student.Maths = GetInt(reader, "Maths");
        student.Physics = GetInt(reader, "Physics");
        student.Chemistry =
            GetInt(reader, "Chemistry");
        student.ComputerScience =
            GetIntOrNull(reader, "ComputerScience");
        student.Biology =
            GetIntOrNull(reader, "Biology");

        return student;
    }

    public async Task<bool> UpdateMarksAsync(
        int rollNumber,
        UpdateMarksRequest marks)
    {
        const string sql = @"
            UPDATE dbo.Students
            SET Tamil = @Tamil,
                English = @English,
                Maths = @Maths,
                Physics = @Physics,
                Chemistry = @Chemistry,
                ComputerScience = @ComputerScience,
                Biology = @Biology
            WHERE RollNumber = @RollNumber";

        await using var connection =
            new SqlConnection(_connectionString);

        await using var command =
            new SqlCommand(sql, connection);

        AddInt(command, "@Tamil", marks.Tamil);
        AddInt(command, "@English", marks.English);
        AddInt(command, "@Maths", marks.Maths);
        AddInt(command, "@Physics", marks.Physics);
        AddInt(command, "@Chemistry",
            marks.Chemistry);
        AddInt(command, "@ComputerScience",
            marks.ComputerScience);
        AddInt(command, "@Biology", marks.Biology);
        AddInt(command, "@RollNumber", rollNumber);

        await connection.OpenAsync();

        int rows =
            await command.ExecuteNonQueryAsync();

        return rows == 1;
    }

    private static void AddInt(
        SqlCommand command,
        string name,
        int? value)
    {
        SqlParameter parameter = command.Parameters
            .Add(name, SqlDbType.Int);

        if (value == null)
        {
            // C# null must be sent as DBNull.
            parameter.Value = DBNull.Value;
        }
        else
        {
            parameter.Value = value.Value;
        }
    }

    private static int GetInt(
        SqlDataReader reader,
        string column)
    {
        int index = reader.GetOrdinal(column);
        return reader.GetInt32(index);
    }

    private static int? GetIntOrNull(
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

    private static string GetText(
        SqlDataReader reader,
        string column)
    {
        int index = reader.GetOrdinal(column);
        return reader.GetString(index);
    }
}
