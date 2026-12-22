using System.Text;
using StudentMarks.Api.Models;
using StudentMarks.Api.Services;
using Xunit;

namespace StudentMarks.Tests;

public class MarksImportServiceTests
{
    private const string Header =
        "RollNumber,Tamil,English,Maths,Physics,"
        + "Chemistry,ComputerScience,Biology\n";

    private readonly FakeMarksRepository _marks
        = new FakeMarksRepository();
    private readonly MarksImportService _service;

    public MarksImportServiceTests()
    {
        var students = new FakeStudentRepository();

        students.Students.Add(
            TestData.ComputerStudent());
        students.Students.Add(
            TestData.BiologyStudent());

        _service = new MarksImportService(
            students, _marks);
    }

    [Fact]
    public async Task Import_CorrectFile()
    {
        ImportResult result = await ImportAsync(
            Header
            + "1001,81,82,83,84,85,86,\n"
            + "1011,71,72,73,74,75,,76\n");

        Assert.Empty(result.Errors);
        Assert.Equal(2, result.UpdatedCount);
        Assert.Equal(2, _marks.SavedRows.Count);
        Assert.Equal(
            76, _marks.SavedRows[1].Marks.Biology);
    }

    [Theory]
    [InlineData("1001,101,82,83,84,85,86,",
        "Tamil")]
    [InlineData("1001,81,x,83,84,85,86,",
        "English")]
    [InlineData("1001,81,82,,84,85,86,",
        "Maths is empty")]
    [InlineData("1001,81,82,83",
        "8 values")]
    [InlineData("9999,81,82,83,84,85,86,",
        "No student")]
    [InlineData("1011,81,82,83,84,85,86,",
        "needs a Biology mark")]
    public async Task Import_WrongLine(
        string line,
        string expectedText)
    {
        ImportResult result =
            await ImportAsync(Header + line);

        string error = Assert.Single(result.Errors);
        Assert.Contains("Line 2", error);
        Assert.Contains(expectedText, error);
    }

    [Fact]
    public async Task Import_OneErrorSavesNothing()
    {
        ImportResult result = await ImportAsync(
            Header
            + "1001,81,82,83,84,85,86,\n"
            + "1011,999,72,73,74,75,,76\n");

        Assert.Single(result.Errors);
        Assert.Empty(_marks.SavedRows);
    }

    [Fact]
    public async Task Import_SameStudentTwice()
    {
        ImportResult result = await ImportAsync(
            Header
            + "1001,81,82,83,84,85,86,\n"
            + "1001,81,82,83,84,85,86,\n");

        string error = Assert.Single(result.Errors);
        Assert.Contains("two times", error);
    }

    [Fact]
    public async Task Import_WrongHeader()
    {
        ImportResult result =
            await ImportAsync("Name,Mark\nArun,90");

        string error = Assert.Single(result.Errors);
        Assert.Contains("first line", error);
    }

    private async Task<ImportResult> ImportAsync(
        string text)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(text);
        using var file = new MemoryStream(bytes);

        return await _service.ImportAsync(
            file, "teacher");
    }
}
