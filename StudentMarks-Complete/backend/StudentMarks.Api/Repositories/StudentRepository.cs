using Microsoft.Data.SqlClient;
using StudentMarks.Api.Models;

namespace StudentMarks.Api.Repositories;

// Reads and writes dbo.Students.
public class StudentRepository
    : SqlRepository, IStudentRepository
{
    // SQL Server error numbers for a value that
    // must be unique but already exists.
    private const int DuplicateKey = 2627;
    private const int DuplicateIndex = 2601;

    public StudentRepository(IConfiguration config)
        : base(config)
    {
    }

    public async Task<Student?> GetAsync(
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
            CreateConnection();
        await using var command =
            new SqlCommand(sql, connection);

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
        student.Attendance =
            GetDecimal(reader, "Attendance");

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

    public async Task<StudentPage> SearchAsync(
        StudentQuery query)
    {
        // An empty filter matches every student.
        const string where = @"
            FROM dbo.StudentResults
            WHERE (@Search = ''
                   OR Name LIKE @Like ESCAPE '\'
                   OR City LIKE @Like ESCAPE '\')
              AND (@Group = ''
                   OR StudyGroup = @Group)
              AND (@Passed IS NULL
                   OR Passed = @Passed)";

        const string countSql =
            "SELECT COUNT(*) " + where;

        // The column name cannot be a parameter.
        // So we choose it from fixed text and
        // never use the text sent by the user.
        string orderBy = "RollNumber";

        if (query.Sort == "name")
        {
            orderBy = "Name, RollNumber";
        }
        else if (query.Sort == "total")
        {
            orderBy = "Total DESC, RollNumber";
        }

        string pageSql = @"
            SELECT RollNumber, Name, City,
                   StudyGroup, Total, Passed "
            + where
            + " ORDER BY " + orderBy
            + @"
            OFFSET @Skip ROWS
            FETCH NEXT @Take ROWS ONLY";

        var page = new StudentPage();
        page.Page = query.Page;
        page.PageSize = query.PageSize;

        await using var connection =
            CreateConnection();
        await connection.OpenAsync();

        await using var countCommand =
            new SqlCommand(countSql, connection);
        AddFilters(countCommand, query);

        page.TotalCount = Convert.ToInt32(
            await countCommand.ExecuteScalarAsync());

        await using var pageCommand =
            new SqlCommand(pageSql, connection);
        AddFilters(pageCommand, query);
        AddInt(pageCommand, "@Skip",
            (query.Page - 1) * query.PageSize);
        AddInt(pageCommand, "@Take",
            query.PageSize);

        await using var reader =
            await pageCommand.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            var item = new StudentListItem();

            item.RollNumber =
                GetInt(reader, "RollNumber");
            item.Name = GetText(reader, "Name");
            item.City = GetText(reader, "City");
            item.StudyGroup =
                GetText(reader, "StudyGroup");
            item.Total = GetInt(reader, "Total");
            item.Passed =
                GetInt(reader, "Passed") == 1;

            page.Items.Add(item);
        }

        return page;
    }

    public async Task<bool> AddAsync(
        Student student,
        User login)
    {
        const string studentSql = @"
            INSERT INTO dbo.Students
            (
                RollNumber, Name, Age, Standard,
                School, City, BloodGroup,
                StudyGroup, Attendance,
                Tamil, English, Maths,
                Physics, Chemistry,
                ComputerScience, Biology
            )
            VALUES
            (
                @RollNumber, @Name, @Age, @Standard,
                @School, @City, @BloodGroup,
                @StudyGroup, @Attendance,
                @Tamil, @English, @Maths,
                @Physics, @Chemistry,
                @ComputerScience, @Biology
            )";

        const string userSql = @"
            INSERT INTO dbo.Users
            (
                UserName, PasswordHash,
                Role, RollNumber
            )
            VALUES
            (
                @UserName, @PasswordHash,
                @Role, @RollNumber
            )";

        await using var connection =
            CreateConnection();
        await connection.OpenAsync();

        // Transaction: both rows are saved, or
        // nothing is saved. Without Commit, the
        // database removes the changes.
        await using var transaction =
            connection.BeginTransaction();

        try
        {
            await using var studentCommand =
                new SqlCommand(studentSql,
                    connection, transaction);

            AddInt(studentCommand, "@RollNumber",
                student.RollNumber);
            AddText(studentCommand, "@Name",
                student.Name);
            AddInt(studentCommand, "@Age",
                student.Age);
            AddInt(studentCommand, "@Standard",
                student.Standard);
            AddText(studentCommand, "@School",
                student.School);
            AddText(studentCommand, "@City",
                student.City);
            AddText(studentCommand, "@BloodGroup",
                student.BloodGroup);
            AddText(studentCommand, "@StudyGroup",
                student.StudyGroup);
            AddDecimal(studentCommand, "@Attendance",
                student.Attendance);
            AddInt(studentCommand, "@Tamil",
                student.Tamil);
            AddInt(studentCommand, "@English",
                student.English);
            AddInt(studentCommand, "@Maths",
                student.Maths);
            AddInt(studentCommand, "@Physics",
                student.Physics);
            AddInt(studentCommand, "@Chemistry",
                student.Chemistry);
            AddInt(studentCommand,
                "@ComputerScience",
                student.ComputerScience);
            AddInt(studentCommand, "@Biology",
                student.Biology);

            await studentCommand
                .ExecuteNonQueryAsync();

            await using var userCommand =
                new SqlCommand(userSql,
                    connection, transaction);

            AddText(userCommand, "@UserName",
                login.UserName);
            AddText(userCommand, "@PasswordHash",
                login.PasswordHash);
            AddText(userCommand, "@Role",
                login.Role);
            AddInt(userCommand, "@RollNumber",
                login.RollNumber);

            await userCommand.ExecuteNonQueryAsync();

            await transaction.CommitAsync();
            return true;
        }
        catch (SqlException error)
            when (error.Number == DuplicateKey
               || error.Number == DuplicateIndex)
        {
            return false;
        }
    }

    public async Task<bool> UpdateDetailsAsync(
        int rollNumber,
        StudentDetailsRequest details)
    {
        const string sql = @"
            UPDATE dbo.Students
            SET Name = @Name,
                Age = @Age,
                City = @City,
                BloodGroup = @BloodGroup,
                Attendance = @Attendance
            WHERE RollNumber = @RollNumber";

        await using var connection =
            CreateConnection();
        await using var command =
            new SqlCommand(sql, connection);

        AddText(command, "@Name", details.Name);
        AddInt(command, "@Age", details.Age);
        AddText(command, "@City", details.City);
        AddText(command, "@BloodGroup",
            details.BloodGroup);
        AddDecimal(command, "@Attendance",
            details.Attendance!.Value);
        AddInt(command, "@RollNumber", rollNumber);

        await connection.OpenAsync();

        int rows =
            await command.ExecuteNonQueryAsync();

        return rows == 1;
    }

    public async Task<bool> DeleteAsync(
        int rollNumber)
    {
        // Order matters. Users and MarksHistory
        // point to Students (foreign key), so
        // they must go first.
        string[] statements =
        {
            "DELETE FROM dbo.MarksHistory "
                + "WHERE RollNumber = @RollNumber",
            "DELETE FROM dbo.Users "
                + "WHERE RollNumber = @RollNumber",
            "DELETE FROM dbo.Students "
                + "WHERE RollNumber = @RollNumber"
        };

        await using var connection =
            CreateConnection();
        await connection.OpenAsync();

        await using var transaction =
            connection.BeginTransaction();

        int rows = 0;

        for (int i = 0; i < statements.Length; i++)
        {
            await using var command =
                new SqlCommand(statements[i],
                    connection, transaction);

            AddInt(command,
                "@RollNumber", rollNumber);

            // After the loop, rows has the count
            // of the last one: dbo.Students.
            rows =
                await command.ExecuteNonQueryAsync();
        }

        await transaction.CommitAsync();

        return rows == 1;
    }

    private static void AddFilters(
        SqlCommand command,
        StudentQuery query)
    {
        string search = query.Search ?? "";

        AddText(command, "@Search", search);
        AddText(command, "@Group",
            query.Group ?? "");

        // In LIKE, % and _ and [ have a special
        // meaning. The \ makes them normal text.
        string text = search
            .Replace(@"\", @"\\")
            .Replace("%", @"\%")
            .Replace("_", @"\_")
            .Replace("[", @"\[");

        AddText(command, "@Like", "%" + text + "%");

        int? passed = null;

        if (query.Result == "pass")
        {
            passed = 1;
        }
        else if (query.Result == "fail")
        {
            passed = 0;
        }

        AddInt(command, "@Passed", passed);
    }
}
