using Microsoft.Extensions.Logging.Abstractions;
using StudentMarks.Api.Models;
using StudentMarks.Api.Services;
using Xunit;

namespace StudentMarks.Tests;

// Every test has three parts:
// Arrange: prepare the data
// Act:     call one method
// Assert:  check the result
public class StudentServiceTests
{
    private readonly FakeStudentRepository _students
        = new FakeStudentRepository();
    private readonly FakeMarksRepository _marks
        = new FakeMarksRepository();
    private readonly StudentService _service;

    // xUnit creates a new object for every test,
    // so tests do not disturb each other.
    public StudentServiceTests()
    {
        _service = new StudentService(
            _students,
            _marks,
            new FakePasswordService(),
            NullLogger<StudentService>.Instance);
    }

    [Fact]
    public async Task Get_AddsTotalAndPercentage()
    {
        _students.Students.Add(
            TestData.ComputerStudent());

        var result = await _service.GetAsync(1001);

        Assert.True(result.Success);
        Assert.Equal(529, result.Value!.Total);
        Assert.Equal(600, result.Value.MaxTotal);
        Assert.Equal(88.17m, result.Value.Percentage);
        Assert.True(result.Value.Passed);
    }

    // One test, many values. 35 is the limit.
    [Theory]
    [InlineData(34, false)]
    [InlineData(35, true)]
    [InlineData(36, true)]
    public async Task Get_OneSubjectDecidesPass(
        int mathsMark,
        bool expected)
    {
        Student student =
            TestData.ComputerStudent();
        student.Maths = mathsMark;
        _students.Students.Add(student);

        var result = await _service.GetAsync(1001);

        Assert.Equal(expected, result.Value!.Passed);
    }

    [Fact]
    public async Task Get_BiologyIsTheLastSubject()
    {
        _students.Students.Add(
            TestData.BiologyStudent());

        var result = await _service.GetAsync(1011);

        List<SubjectMark> subjects =
            result.Value!.Subjects;

        Assert.Equal(6, subjects.Count);
        Assert.Equal("Biology", subjects[5].Name);
    }

    [Fact]
    public async Task Get_UnknownRollNumber()
    {
        var result = await _service.GetAsync(9999);

        Assert.Equal(
            ErrorType.NotFound, result.Error);
    }

    [Fact]
    public async Task UpdateMarks_WrongSubject()
    {
        _students.Students.Add(
            TestData.BiologyStudent());

        // Computer marks for a Biology student
        var result = await _service.UpdateMarksAsync(
            1011,
            TestData.ComputerMarks(),
            "teacher");

        Assert.Equal(
            ErrorType.Invalid, result.Error);
        Assert.Empty(_marks.SavedRows);
    }

    [Fact]
    public async Task UpdateMarks_SavesTheRow()
    {
        _students.Students.Add(
            TestData.ComputerStudent());

        var result = await _service.UpdateMarksAsync(
            1001,
            TestData.ComputerMarks(),
            "teacher");

        Assert.True(result.Success);
        Assert.Single(_marks.SavedRows);
    }

    [Fact]
    public async Task Create_SavesHashNotPassword()
    {
        var result = await _service.CreateAsync(
            NewStudent(1050));

        Assert.True(result.Success);
        Assert.Equal(
            "temporary",
            result.Value!.TemporaryPassword);
        Assert.Equal(
            "hash:temporary",
            _students.LastLogin!.PasswordHash);
    }

    [Fact]
    public async Task Create_SameRollNumberTwice()
    {
        await _service.CreateAsync(NewStudent(1050));

        var result = await _service.CreateAsync(
            NewStudent(1050));

        Assert.Equal(
            ErrorType.Conflict, result.Error);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(-5, 1)]
    [InlineData(3, 3)]
    public async Task Search_CorrectsPageNumber(
        int asked,
        int expected)
    {
        var query = new StudentQuery();
        query.Page = asked;

        StudentPage page =
            await _service.SearchAsync(query);

        Assert.Equal(expected, page.Page);
    }

    private static CreateStudentRequest NewStudent(
        int rollNumber)
    {
        var request = new CreateStudentRequest();

        request.RollNumber = rollNumber;
        request.Name = "New Student";
        request.Age = 17;
        request.City = "Vellore";
        request.BloodGroup = "O+";
        request.Attendance = 90;
        request.StudyGroup =
            SubjectRules.ComputerMaths;
        request.Marks = TestData.ComputerMarks();

        return request;
    }
}
