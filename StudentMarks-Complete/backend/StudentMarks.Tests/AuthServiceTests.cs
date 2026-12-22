using Microsoft.Extensions.Logging.Abstractions;
using StudentMarks.Api.Models;
using StudentMarks.Api.Services;
using Xunit;

namespace StudentMarks.Tests;

public class AuthServiceTests
{
    private readonly FakeUserRepository _users
        = new FakeUserRepository();
    private readonly FakeClock _clock
        = new FakeClock();
    private readonly AuthService _service;

    public AuthServiceTests()
    {
        _users.User.UserName = "teacher";
        _users.User.PasswordHash = "hash:good";
        _users.User.Role = Roles.Teacher;

        _service = new AuthService(
            _users,
            new FakePasswordService(),
            _clock,
            NullLogger<AuthService>.Instance);
    }

    [Fact]
    public async Task Login_CorrectPassword()
    {
        var result = await _service.CheckLoginAsync(
            "teacher", "good");

        Assert.True(result.Success);
    }

    [Fact]
    public async Task Login_SameMessageForBothErrors()
    {
        var wrongPassword =
            await _service.CheckLoginAsync(
                "teacher", "bad");
        var wrongName =
            await _service.CheckLoginAsync(
                "nobody", "bad");

        Assert.Equal(
            wrongName.Message,
            wrongPassword.Message);
    }

    [Fact]
    public async Task Login_LocksAfterFiveWrong()
    {
        await FailAsync(5);

        // Even the correct password is refused.
        var result = await _service.CheckLoginAsync(
            "teacher", "good");

        Assert.Equal(ErrorType.Locked, result.Error);
    }

    [Fact]
    public async Task Login_FourWrongIsNotLocked()
    {
        await FailAsync(4);

        var result = await _service.CheckLoginAsync(
            "teacher", "good");

        Assert.True(result.Success);
        Assert.Equal(0, _users.User.FailedCount);
    }

    [Fact]
    public async Task Login_WorksAfterLockTime()
    {
        await FailAsync(5);

        // Move the clock. No need to wait.
        _clock.Now = _clock.Now.AddMinutes(16);

        var result = await _service.CheckLoginAsync(
            "teacher", "good");

        Assert.True(result.Success);
    }

    [Theory]
    [InlineData("bad", "newpassword")]
    [InlineData("good", "good")]
    public async Task ChangePassword_Refused(
        string current,
        string newPassword)
    {
        var result =
            await _service.ChangePasswordAsync(
                "teacher", current, newPassword);

        Assert.Equal(
            ErrorType.Invalid, result.Error);
        Assert.Equal(
            "hash:good", _users.User.PasswordHash);
    }

    [Fact]
    public async Task ChangePassword_SavesNewHash()
    {
        await _service.ChangePasswordAsync(
            "teacher", "good", "newpassword");

        Assert.Equal(
            "hash:newpassword",
            _users.User.PasswordHash);
    }

    private async Task FailAsync(int times)
    {
        for (int i = 0; i < times; i++)
        {
            await _service.CheckLoginAsync(
                "teacher", "bad");
        }
    }
}
