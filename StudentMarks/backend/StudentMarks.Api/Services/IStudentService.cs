using StudentMarks.Api.Models;

namespace StudentMarks.Api.Services;

public interface IStudentService
{
    // Returns null when the roll number
    // does not exist.
    Task<StudentResponse?> GetAsync(int rollNumber);

    Task<UpdateMarksResult> UpdateMarksAsync(
        int rollNumber,
        UpdateMarksRequest marks);
}
