using StudentMarks.Api.Models;

namespace StudentMarks.Api.Repositories;

public interface IMarksRepository
{
    // Saves all rows and their history, or none.
    Task UpdateAsync(
        List<MarksRow> rows,
        string changedBy);

    // Newest change first.
    Task<List<MarkChange>> GetHistoryAsync(
        int rollNumber);

    // Students whose mark in one subject is
    // between minimum and maximum.
    Task<List<SubjectMatch>> FindAsync(
        string subject,
        int minimum,
        int maximum);
}
