namespace StudentMarks.Api.Models;

// Filters from the URL, for example:
// ?search=arun&group=Maths Biology&page=2
// "string?" because an empty filter arrives as
// null. A plain "string" is required, so the API
// would answer 400.
public class StudentQuery
{
    public string? Search { get; set; }
    public string? Group { get; set; }

    // "pass", "fail" or empty for all
    public string? Result { get; set; }

    // "rollNumber", "name" or "total"
    public string? Sort { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 8;
}

// One line of the class list.
public class StudentListItem
{
    public int RollNumber { get; set; }
    public string Name { get; set; } = "";
    public string City { get; set; } = "";
    public string StudyGroup { get; set; } = "";
    public int Total { get; set; }
    public bool Passed { get; set; }
}

// One page of the class list.
public class StudentPage
{
    public List<StudentListItem> Items { get; set; }
        = new List<StudentListItem>();

    public int Page { get; set; }
    public int PageSize { get; set; }

    // All matching students, not only this page.
    public int TotalCount { get; set; }
}
