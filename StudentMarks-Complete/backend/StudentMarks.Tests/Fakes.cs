using StudentMarks.Api.Models;
using StudentMarks.Api.Repositories;
using StudentMarks.Api.Services;

namespace StudentMarks.Tests;

// A fake keeps the data in memory. So a test does
// not need SQL Server, and it is very fast.

public class FakeStudentRepository
    : IStudentRepository
{
    public List<Student> Students { get; }
        = new List<Student>();

    public User? LastLogin { get; private set; }

    public Task<Student?> GetAsync(int rollNumber)
    {
        for (int i = 0; i < Students.Count; i++)
        {
            if (Students[i].RollNumber == rollNumber)
            {
                return Task.FromResult<Student?>(
                    Students[i]);
            }
        }

        return Task.FromResult<Student?>(null);
    }

    public Task<StudentPage> SearchAsync(
        StudentQuery query)
    {
        var page = new StudentPage();
        page.Page = query.Page;
        page.PageSize = query.PageSize;
        return Task.FromResult(page);
    }

    public async Task<bool> AddAsync(
        Student student,
        User login)
    {
        if (await GetAsync(student.RollNumber)
            != null)
        {
            return false;
        }

        Students.Add(student);
        LastLogin = login;
        return true;
    }

    public Task<bool> UpdateDetailsAsync(
        int rollNumber,
        StudentDetailsRequest details)
    {
        return Task.FromResult(true);
    }

    public Task<bool> DeleteAsync(int rollNumber)
    {
        return Task.FromResult(false);
    }
}

public class FakeMarksRepository : IMarksRepository
{
    // Tests look here to see what was saved.
    public List<MarksRow> SavedRows { get; }
        = new List<MarksRow>();

    public Task UpdateAsync(
        List<MarksRow> rows,
        string changedBy)
    {
        for (int i = 0; i < rows.Count; i++)
        {
            SavedRows.Add(rows[i]);
        }

        return Task.CompletedTask;
    }

    public Task<List<MarkChange>> GetHistoryAsync(
        int rollNumber)
    {
        return Task.FromResult(
            new List<MarkChange>());
    }

    public Task<List<SubjectMatch>> FindAsync(
        string subject,
        int minimum,
        int maximum)
    {
        return Task.FromResult(
            new List<SubjectMatch>());
    }
}

// Works like the SQL in UserRepository.
public class FakeUserRepository : IUserRepository
{
    public User User { get; } = new User();

    public Task<User?> GetAsync(string userName)
    {
        if (userName == User.UserName)
        {
            return Task.FromResult<User?>(User);
        }

        return Task.FromResult<User?>(null);
    }

    public Task AddFailureAsync(
        string userName,
        int maxAttempts,
        DateTime lockUntil)
    {
        User.FailedCount++;

        if (User.FailedCount >= maxAttempts)
        {
            User.FailedCount = 0;
            User.LockedUntil = lockUntil;
        }

        return Task.CompletedTask;
    }

    public Task ClearFailuresAsync(string userName)
    {
        User.FailedCount = 0;
        User.LockedUntil = null;
        return Task.CompletedTask;
    }

    public Task UpdatePasswordAsync(
        string userName,
        string passwordHash)
    {
        User.PasswordHash = passwordHash;
        return Task.CompletedTask;
    }
}

// Real hashing is slow on purpose. In a test we
// only add "hash:" before the password.
public class FakePasswordService : IPasswordService
{
    public string Hash(string password)
    {
        return "hash:" + password;
    }

    public bool IsCorrect(
        string passwordHash,
        string password)
    {
        return passwordHash == Hash(password);
    }

    public string CreateTemporary()
    {
        return "temporary";
    }
}

// A clock that we can move in a test.
public class FakeClock : TimeProvider
{
    public DateTimeOffset Now { get; set; } =
        new DateTimeOffset(
            2026, 12, 21, 10, 0, 0, TimeSpan.Zero);

    public override DateTimeOffset GetUtcNow()
    {
        return Now;
    }
}

public static class TestData
{
    public static Student ComputerStudent()
    {
        var student = new Student();

        student.RollNumber = 1001;
        student.Name = "Arun Kumar";
        student.StudyGroup =
            SubjectRules.ComputerMaths;
        student.Tamil = 88;
        student.English = 76;
        student.Maths = 95;
        student.Physics = 89;
        student.Chemistry = 84;
        student.ComputerScience = 97;

        return student;
    }

    public static Student BiologyStudent()
    {
        var student = new Student();

        student.RollNumber = 1011;
        student.Name = "Harini Sundar";
        student.StudyGroup =
            SubjectRules.MathsBiology;
        student.Tamil = 93;
        student.English = 89;
        student.Maths = 94;
        student.Physics = 91;
        student.Chemistry = 96;
        student.Biology = 98;

        return student;
    }

    public static UpdateMarksRequest ComputerMarks()
    {
        var marks = new UpdateMarksRequest();

        marks.Tamil = 50;
        marks.English = 50;
        marks.Maths = 50;
        marks.Physics = 50;
        marks.Chemistry = 50;
        marks.ComputerScience = 50;

        return marks;
    }
}
