using System.ComponentModel.DataAnnotations;

namespace StudentMarks.Api.Models;

// int? + [Required]: if a subject is missing in the
// JSON we return 400. With a plain int it would
// silently become 0 and overwrite the real mark.
public class UpdateMarksRequest
{
    [Required, Range(0, 100)]
    public int? Tamil { get; set; }

    [Required, Range(0, 100)]
    public int? English { get; set; }

    [Required, Range(0, 100)]
    public int? Maths { get; set; }

    [Required, Range(0, 100)]
    public int? Physics { get; set; }

    [Required, Range(0, 100)]
    public int? Chemistry { get; set; }

    // Not [Required]: it depends on the group.
    // StudentService checks that the right one
    // of these two is sent.
    [Range(0, 100)]
    public int? ComputerScience { get; set; }

    [Range(0, 100)]
    public int? Biology { get; set; }
}
