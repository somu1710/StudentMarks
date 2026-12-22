using StudentMarks.Api.Models;
using StudentMarks.Api.Repositories;

namespace StudentMarks.Api.Services;

public interface IMarksImportService
{
    Task<ImportResult> ImportAsync(
        Stream file,
        string changedBy);
}

// Updates marks from a CSV file.
// Rule: if one line has an error, nothing is
// saved. The teacher corrects the file and
// uploads it again.
public class MarksImportService
    : IMarksImportService
{
    private const string Header =
        "RollNumber,Tamil,English,Maths,Physics,"
        + "Chemistry,ComputerScience,Biology";

    private const int MaxRows = 500;

    private readonly IStudentRepository _students;
    private readonly IMarksRepository _marks;

    public MarksImportService(
        IStudentRepository students,
        IMarksRepository marks)
    {
        _students = students;
        _marks = marks;
    }

    public async Task<ImportResult> ImportAsync(
        Stream file,
        string changedBy)
    {
        var result = new ImportResult();
        var rows = new List<MarksRow>();

        using var reader = new StreamReader(file);

        string? header = await reader.ReadLineAsync();

        if (header == null
            || header.Trim() != Header)
        {
            result.Errors.Add(
                "The first line must be: " + Header);
            return result;
        }

        int lineNumber = 1;
        string? line = await reader.ReadLineAsync();

        while (line != null)
        {
            lineNumber++;

            if (rows.Count == MaxRows)
            {
                result.Errors.Add(
                    "The file has more than "
                    + MaxRows + " students.");
                return result;
            }

            // Skip empty lines at the end.
            if (line.Trim() != "")
            {
                string? error = await CheckLineAsync(
                    line, rows);

                if (error != null)
                {
                    result.Errors.Add(
                        "Line " + lineNumber
                        + ": " + error);
                }
            }

            line = await reader.ReadLineAsync();
        }

        if (result.Errors.Count == 0
            && rows.Count == 0)
        {
            result.Errors.Add(
                "The file has no students.");
        }

        if (result.Errors.Count > 0)
        {
            return result;
        }

        await _marks.UpdateAsync(rows, changedBy);

        result.UpdatedCount = rows.Count;
        return result;
    }

    // Returns the error text, or null when the
    // line is correct. A correct line is added
    // to rows.
    private async Task<string?> CheckLineAsync(
        string line,
        List<MarksRow> rows)
    {
        string[] parts = line.Split(',');
        int subjectCount = SubjectRules.Names.Length;

        if (parts.Length != subjectCount + 1)
        {
            return "It must have "
                + (subjectCount + 1) + " values.";
        }

        if (!int.TryParse(
            parts[0].Trim(), out int rollNumber))
        {
            return "Roll number is not a number.";
        }

        for (int i = 0; i < rows.Count; i++)
        {
            if (rows[i].RollNumber == rollNumber)
            {
                return "Roll number " + rollNumber
                    + " is in the file two times.";
            }
        }

        var values = new int?[subjectCount];

        for (int i = 0; i < subjectCount; i++)
        {
            string text = parts[i + 1].Trim();
            string name = SubjectRules.Names[i];

            // Empty is allowed only for the last
            // two: one of them is not used.
            if (text == "")
            {
                if (i < 5)
                {
                    return name + " is empty.";
                }

                continue;
            }

            if (!int.TryParse(text, out int mark)
                || mark < 0
                || mark > SubjectRules.MaxMark)
            {
                return name + " must be a whole "
                    + "number from 0 to 100.";
            }

            values[i] = mark;
        }

        var marks = new UpdateMarksRequest();

        marks.Tamil = values[0];
        marks.English = values[1];
        marks.Maths = values[2];
        marks.Physics = values[3];
        marks.Chemistry = values[4];
        marks.ComputerScience = values[5];
        marks.Biology = values[6];

        Student? student =
            await _students.GetAsync(rollNumber);

        if (student == null)
        {
            return "No student has roll number "
                + rollNumber + ".";
        }

        string? error = SubjectRules.CheckGroup(
            student.StudyGroup, marks);

        if (error != null)
        {
            return error;
        }

        var row = new MarksRow();
        row.RollNumber = rollNumber;
        row.Marks = marks;
        rows.Add(row);

        return null;
    }
}
