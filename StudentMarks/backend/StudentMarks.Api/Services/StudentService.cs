using StudentMarks.Api.Models;
using StudentMarks.Api.Repositories;

namespace StudentMarks.Api.Services;

// Business rules: subjects of each group,
// total, percentage, pass or fail.
public class StudentService : IStudentService
{
    private const int PassMark = 35;
    private const int MaxMark = 100;

    private readonly IStudentRepository _repository;

    public StudentService(
        IStudentRepository repository)
    {
        _repository = repository;
    }

    public async Task<StudentResponse?> GetAsync(
        int rollNumber)
    {
        Student? student = await _repository
            .GetByRollNumberAsync(rollNumber);

        if (student == null)
        {
            return null;
        }

        return BuildResponse(student);
    }

    public async Task<UpdateMarksResult>
        UpdateMarksAsync(
            int rollNumber,
            UpdateMarksRequest marks)
    {
        var result = new UpdateMarksResult();

        Student? student = await _repository
            .GetByRollNumberAsync(rollNumber);

        if (student == null)
        {
            return result;
        }

        result.Error = CheckGroupSubject(
            student.StudyGroup, marks);

        if (result.Error != null)
        {
            return result;
        }

        await _repository
            .UpdateMarksAsync(rollNumber, marks);

        // Read again, so the page shows
        // what is really saved.
        result.Student = await GetAsync(rollNumber);

        return result;
    }

    // Maths Biology needs only a Biology mark.
    // Computer Maths needs only a Computer
    // Science mark. Returns null when correct.
    private static string? CheckGroupSubject(
        string studyGroup,
        UpdateMarksRequest marks)
    {
        bool hasBiology = marks.Biology != null;
        bool hasComputer =
            marks.ComputerScience != null;

        if (studyGroup == StudyGroups.MathsBiology)
        {
            if (hasBiology && !hasComputer)
            {
                return null;
            }

            return "This group needs a Biology mark "
                + "and no Computer Science mark.";
        }

        if (hasComputer && !hasBiology)
        {
            return null;
        }

        return "This group needs a Computer Science "
            + "mark and no Biology mark.";
    }

    private static StudentResponse BuildResponse(
        Student student)
    {
        var response = new StudentResponse();

        response.RollNumber = student.RollNumber;
        response.Name = student.Name;
        response.Age = student.Age;
        response.Standard = student.Standard;
        response.School = student.School;
        response.City = student.City;
        response.BloodGroup = student.BloodGroup;
        response.StudyGroup = student.StudyGroup;
        response.Attendance = student.Attendance;

        AddSubject(response,
            "tamil", "Tamil",
            student.Tamil);
        AddSubject(response,
            "english", "English",
            student.English);
        AddSubject(response,
            "maths", "Maths",
            student.Maths);
        AddSubject(response,
            "physics", "Physics",
            student.Physics);
        AddSubject(response,
            "chemistry", "Chemistry",
            student.Chemistry);

        // The last subject depends on the group.
        if (student.Biology != null)
        {
            AddSubject(response,
                "biology", "Biology",
                student.Biology.Value);
        }

        if (student.ComputerScience != null)
        {
            AddSubject(response,
                "computerScience",
                "Computer Science",
                student.ComputerScience.Value);
        }

        int total = 0;
        bool passed = true;

        for (int i = 0;
             i < response.Subjects.Count;
             i++)
        {
            SubjectMark subject =
                response.Subjects[i];

            total = total + subject.Mark;

            // One failed subject fails the student.
            if (!subject.Passed)
            {
                passed = false;
            }
        }

        int maxTotal =
            response.Subjects.Count * MaxMark;

        response.PassMark = PassMark;
        response.Total = total;
        response.MaxTotal = maxTotal;
        response.Passed = passed;

        // 100m makes it decimal division.
        response.Percentage = Math.Round(
            total * 100m / maxTotal, 2);

        return response;
    }

    private static void AddSubject(
        StudentResponse response,
        string code,
        string name,
        int mark)
    {
        var subject = new SubjectMark();

        subject.Code = code;
        subject.Name = name;
        subject.Mark = mark;
        subject.Passed = mark >= PassMark;

        response.Subjects.Add(subject);
    }
}
