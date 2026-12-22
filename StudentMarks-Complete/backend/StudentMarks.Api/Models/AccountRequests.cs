using System.ComponentModel.DataAnnotations;

namespace StudentMarks.Api.Models;

public class ChangePasswordRequest
{
    [Required, MaxLength(100)]
    public string CurrentPassword { get; set; } = "";

    [Required]
    [StringLength(100, MinimumLength = 8,
        ErrorMessage = "The new password must "
            + "have at least 8 characters.")]
    public string NewPassword { get; set; } = "";
}

// Sent to a mobile app or Postman.
public class TokenResponse
{
    public string Token { get; set; } = "";
    public DateTime ExpiresAt { get; set; }
}

public class AskRequest
{
    [Required, MaxLength(500)]
    public string Question { get; set; } = "";
}

public class AskResponse
{
    public string Answer { get; set; } = "";
}
