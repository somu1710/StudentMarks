namespace StudentMarks.Api.Models;

// One row of the dbo.Users table.
public class User
{
    public string UserName { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = "";

    // Only students have a roll number.
    public int? RollNumber { get; set; }
}

// Same values as the CHECK in Users.sql.
public static class Roles
{
    public const string Teacher = "Teacher";
    public const string Student = "Student";
}
