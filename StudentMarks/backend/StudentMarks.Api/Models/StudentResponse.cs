namespace StudentMarks.Api.Models;

// What the API sends to the React page.
public class StudentResponse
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

    public List<SubjectMark> Subjects { get; set; }
        = new List<SubjectMark>();

    public int PassMark { get; set; }
    public int Total { get; set; }
    public int MaxTotal { get; set; }
    public decimal Percentage { get; set; }
    public bool Passed { get; set; }
}

public class SubjectMark
{
    // Same name as the field in UpdateMarksRequest.
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public int Mark { get; set; }
    public bool Passed { get; set; }
}
