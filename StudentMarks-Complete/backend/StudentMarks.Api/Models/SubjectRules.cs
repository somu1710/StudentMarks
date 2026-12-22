namespace StudentMarks.Api.Models;

// Rules about subjects, in one place.
// Used by the service, the CSV upload
// and the repositories.
public static class SubjectRules
{
    // Also in the view dbo.StudentResults.
    public const int PassMark = 35;
    public const int MaxMark = 100;

    public const string ComputerMaths =
        "Computer Maths";
    public const string MathsBiology =
        "Maths Biology";

    // Same names as the table columns.
    public static readonly string[] Names =
    {
        "Tamil",
        "English",
        "Maths",
        "Physics",
        "Chemistry",
        "ComputerScience",
        "Biology"
    };

    // Same order as Names.
    public static int?[] ToArray(
        UpdateMarksRequest marks)
    {
        return new int?[]
        {
            marks.Tamil,
            marks.English,
            marks.Maths,
            marks.Physics,
            marks.Chemistry,
            marks.ComputerScience,
            marks.Biology
        };
    }

    // Maths Biology needs only a Biology mark.
    // Computer Maths needs only a Computer
    // Science mark. Returns null when correct.
    public static string? CheckGroup(
        string studyGroup,
        UpdateMarksRequest marks)
    {
        bool hasBiology = marks.Biology != null;
        bool hasComputer =
            marks.ComputerScience != null;

        if (studyGroup == MathsBiology)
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
}
