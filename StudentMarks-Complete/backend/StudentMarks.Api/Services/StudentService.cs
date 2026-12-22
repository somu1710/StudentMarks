using StudentMarks.Api.Models;
using StudentMarks.Api.Repositories;

namespace StudentMarks.Api.Services;

// Business rules for students: total,
// percentage, pass or fail, add and delete.
public class StudentService : IStudentService
{
    private const string SchoolName =
        "AVM Matriculation School";
    private const int Standard = 12;
    private const int MaxPageSize = 50;

    private readonly IStudentRepository _students;
    private readonly IMarksRepository _marks;
    private readonly IPasswordService _passwords;
    private readonly ILogger<StudentService>
        _logger;

    public StudentService(
        IStudentRepository students,
        IMarksRepository marks,
        IPasswordService passwords,
        ILogger<StudentService> logger)
    {
        _students = students;
        _marks = marks;
        _passwords = passwords;
        _logger = logger;
    }

    public async Task<ServiceResult<StudentResponse>>
        GetAsync(int rollNumber)
    {
        Student? student =
            await _students.GetAsync(rollNumber);

        if (student == null)
        {
            return NotFound<StudentResponse>(
                rollNumber);
        }

        return ServiceResult<StudentResponse>.Ok(
            BuildResponse(student));
    }

    public async Task<StudentPage> SearchAsync(
        StudentQuery query)
    {
        // Correct strange values from the URL.
        if (query.Page < 1)
        {
            query.Page = 1;
        }

        if (query.PageSize < 1
            || query.PageSize > MaxPageSize)
        {
            query.PageSize = MaxPageSize;
        }

        query.Search = query.Search?.Trim();

        return await _students.SearchAsync(query);
    }

    public async
        Task<ServiceResult<CreateStudentResponse>>
        CreateAsync(CreateStudentRequest request)
    {
        // .Value is safe: [Required] is already
        // checked before the controller runs.
        UpdateMarksRequest marks = request.Marks!;

        string? error = SubjectRules.CheckGroup(
            request.StudyGroup, marks);

        if (error != null)
        {
            return ServiceResult<
                CreateStudentResponse>.Fail(
                    ErrorType.Invalid, error);
        }

        int rollNumber = request.RollNumber!.Value;

        var student = new Student();

        student.RollNumber = rollNumber;
        student.Name = request.Name.Trim();
        student.Age = request.Age!.Value;
        student.Standard = Standard;
        student.School = SchoolName;
        student.City = request.City.Trim();
        student.BloodGroup = request.BloodGroup;
        student.StudyGroup = request.StudyGroup;
        student.Attendance =
            request.Attendance!.Value;
        student.Tamil = marks.Tamil!.Value;
        student.English = marks.English!.Value;
        student.Maths = marks.Maths!.Value;
        student.Physics = marks.Physics!.Value;
        student.Chemistry = marks.Chemistry!.Value;
        student.ComputerScience =
            marks.ComputerScience;
        student.Biology = marks.Biology;

        string password =
            _passwords.CreateTemporary();

        var login = new User();

        login.UserName = rollNumber.ToString();
        login.PasswordHash =
            _passwords.Hash(password);
        login.Role = Roles.Student;
        login.RollNumber = rollNumber;

        bool added =
            await _students.AddAsync(student, login);

        if (!added)
        {
            return ServiceResult<
                CreateStudentResponse>.Fail(
                    ErrorType.Conflict,
                    "Roll number " + rollNumber
                    + " already exists.");
        }

        _logger.LogInformation(
            "Student {RollNumber} added",
            rollNumber);

        var response = new CreateStudentResponse();

        response.UserName = login.UserName;
        response.TemporaryPassword = password;

        return ServiceResult<CreateStudentResponse>
            .Ok(response);
    }

    public async Task<ServiceResult<StudentResponse>>
        UpdateDetailsAsync(
            int rollNumber,
            StudentDetailsRequest details)
    {
        details.Name = details.Name.Trim();
        details.City = details.City.Trim();

        bool updated =
            await _students.UpdateDetailsAsync(
                rollNumber, details);

        if (!updated)
        {
            return NotFound<StudentResponse>(
                rollNumber);
        }

        return await GetAsync(rollNumber);
    }

    public async Task<ServiceResult<bool>>
        DeleteAsync(int rollNumber)
    {
        bool deleted =
            await _students.DeleteAsync(rollNumber);

        if (!deleted)
        {
            return NotFound<bool>(rollNumber);
        }

        _logger.LogInformation(
            "Student {RollNumber} deleted",
            rollNumber);

        return ServiceResult<bool>.Ok(true);
    }

    public async Task<ServiceResult<StudentResponse>>
        UpdateMarksAsync(
            int rollNumber,
            UpdateMarksRequest marks,
            string changedBy)
    {
        Student? student =
            await _students.GetAsync(rollNumber);

        if (student == null)
        {
            return NotFound<StudentResponse>(
                rollNumber);
        }

        string? error = SubjectRules.CheckGroup(
            student.StudyGroup, marks);

        if (error != null)
        {
            return ServiceResult<StudentResponse>
                .Fail(ErrorType.Invalid, error);
        }

        var row = new MarksRow();
        row.RollNumber = rollNumber;
        row.Marks = marks;

        var rows = new List<MarksRow>();
        rows.Add(row);

        await _marks.UpdateAsync(rows, changedBy);

        // Read again, so the page shows
        // what is really saved.
        return await GetAsync(rollNumber);
    }

    private static ServiceResult<T> NotFound<T>(
        int rollNumber)
    {
        return ServiceResult<T>.Fail(
            ErrorType.NotFound,
            "No student has roll number "
            + rollNumber + ".");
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
        AddSubject(response,
            "biology", "Biology",
            student.Biology);
        AddSubject(response,
            "computerScience", "Computer Science",
            student.ComputerScience);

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

        int maxTotal = response.Subjects.Count
            * SubjectRules.MaxMark;

        response.PassMark = SubjectRules.PassMark;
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
        int? mark)
    {
        // The student does not have this subject.
        if (mark == null)
        {
            return;
        }

        var subject = new SubjectMark();

        subject.Code = code;
        subject.Name = name;
        subject.Mark = mark.Value;
        subject.Passed =
            mark.Value >= SubjectRules.PassMark;

        response.Subjects.Add(subject);
    }
}
