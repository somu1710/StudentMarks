namespace StudentMarks.Api.Models;

// One row of the dbo.Students table.
public class Student
{
    public int RollNumber { get; set; }
    public string Name { get; set; } = "";
    public int Age { get; set; }
    public int Standard { get; set; }
    public string School { get; set; } = "";
    public string City { get; set; } = "";
    public string BloodGroup { get; set; } = "";
    public string StudyGroup { get; set; } = "";
    public decimal Attendance { get; set; }

    public int Tamil { get; set; }
    public int English { get; set; }
    public int Maths { get; set; }
    public int Physics { get; set; }
    public int Chemistry { get; set; }

    // Only one of these two has a value.
    // It depends on the group.
    public int? ComputerScience { get; set; }
    public int? Biology { get; set; }
}

// Same values as the CHECK in Setup.sql.
public static class StudyGroups
{
    public const string ComputerMaths =
        "Computer Maths";
    public const string MathsBiology =
        "Maths Biology";
}
