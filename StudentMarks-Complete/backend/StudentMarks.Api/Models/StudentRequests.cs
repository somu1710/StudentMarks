using System.ComponentModel.DataAnnotations;

namespace StudentMarks.Api.Models;

// Edit a student: details only, no marks.
public class StudentDetailsRequest
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = "";

    [Required, Range(14, 25)]
    public int? Age { get; set; }

    [Required, MaxLength(50)]
    public string City { get; set; } = "";

    [Required]
    [RegularExpression("^(A|B|AB|O)[+-]$",
        ErrorMessage = "Blood group is not valid.")]
    public string BloodGroup { get; set; } = "";

    [Required, Range(0, 100)]
    public decimal? Attendance { get; set; }
}

// Add a student: the same details and more.
public class CreateStudentRequest
    : StudentDetailsRequest
{
    [Required, Range(1001, 9999)]
    public int? RollNumber { get; set; }

    [Required]
    [RegularExpression(
        "^(Computer Maths|Maths Biology)$",
        ErrorMessage = "Group is not valid.")]
    public string StudyGroup { get; set; } = "";

    [Required]
    public UpdateMarksRequest? Marks { get; set; }
}

// Shown to the teacher one time only.
public class CreateStudentResponse
{
    public string UserName { get; set; } = "";
    public string TemporaryPassword { get; set; }
        = "";
}
