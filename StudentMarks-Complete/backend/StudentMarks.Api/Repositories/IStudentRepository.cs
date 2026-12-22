using StudentMarks.Api.Models;

namespace StudentMarks.Api.Repositories;

public interface IStudentRepository
{
    Task<Student?> GetAsync(int rollNumber);

    Task<StudentPage> SearchAsync(
        StudentQuery query);

    // Saves the student and the login together.
    // False: the roll number already exists.
    Task<bool> AddAsync(Student student, User login);

    // False: the roll number does not exist.
    Task<bool> UpdateDetailsAsync(
        int rollNumber,
        StudentDetailsRequest details);

    // False: the roll number does not exist.
    Task<bool> DeleteAsync(int rollNumber);
}
