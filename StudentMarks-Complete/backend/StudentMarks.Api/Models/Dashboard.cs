namespace StudentMarks.Api.Models;

// The three results of dbo.GetDashboard.
public class Dashboard
{
    public int StudentCount { get; set; }
    public int PassedCount { get; set; }
    public decimal AverageTotal { get; set; }
    public decimal AverageAttendance { get; set; }

    public List<GroupSummary> Groups { get; set; }
        = new List<GroupSummary>();

    public List<Topper> Toppers { get; set; }
        = new List<Topper>();
}

public class GroupSummary
{
    public string StudyGroup { get; set; } = "";
    public int StudentCount { get; set; }
    public int PassedCount { get; set; }
    public decimal AverageTotal { get; set; }
}

public class Topper
{
    public int Position { get; set; }
    public int RollNumber { get; set; }
    public string Name { get; set; } = "";
    public string StudyGroup { get; set; } = "";
    public int Total { get; set; }
}
