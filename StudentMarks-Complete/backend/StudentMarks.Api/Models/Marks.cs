namespace StudentMarks.Api.Models;

// New marks of one student.
public class MarksRow
{
    public int RollNumber { get; set; }

    public UpdateMarksRequest Marks { get; set; }
        = new UpdateMarksRequest();
}

// One row of the dbo.MarksHistory table.
public class MarkChange
{
    public string Subject { get; set; } = "";
    public int OldMark { get; set; }
    public int NewMark { get; set; }
    public string ChangedBy { get; set; } = "";

    // UTC time
    public DateTime ChangedAt { get; set; }
}

// A student found by a mark in one subject.
public class SubjectMatch
{
    public int RollNumber { get; set; }
    public string Name { get; set; } = "";
    public int Mark { get; set; }
}

// Result of a CSV upload.
public class ImportResult
{
    public int UpdatedCount { get; set; }

    public List<string> Errors { get; set; }
        = new List<string>();
}
