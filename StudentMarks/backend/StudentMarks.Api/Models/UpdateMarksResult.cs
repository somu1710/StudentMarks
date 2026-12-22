namespace StudentMarks.Api.Models;

// Updating marks can end in three ways:
// 1. Student has a value: saved
// 2. Error has a value: wrong subject for the group
// 3. Both are null: roll number does not exist
public class UpdateMarksResult
{
    public StudentResponse? Student { get; set; }
    public string? Error { get; set; }
}
