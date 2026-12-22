using System.ComponentModel.DataAnnotations;

namespace StudentMarks.Api.Models;

public class LoginRequest
{
    [Required, MaxLength(50)]
    public string UserName { get; set; } = "";

    [Required, MaxLength(100)]
    public string Password { get; set; } = "";
}
