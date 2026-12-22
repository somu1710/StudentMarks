using StudentMarks.Api.Models;

namespace StudentMarks.Api.Repositories;

public interface IStudentRepository
{
    Task<Student?> GetByRollNumberAsync(
        int rollNumber);

    // Returns false when the roll number
    // does not exist.
    Task<bool> UpdateMarksAsync(
        int rollNumber,
        UpdateMarksRequest marks);
}
