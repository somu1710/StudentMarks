namespace StudentMarks.Api.Models;

// Sent to React after login.
// The password hash is never sent.
public class UserResponse
{
    public string UserName { get; set; } = "";
    public string Role { get; set; } = "";
    public int? RollNumber { get; set; }
}
