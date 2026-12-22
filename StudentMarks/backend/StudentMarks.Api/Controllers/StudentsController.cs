using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentMarks.Api.Models;
using StudentMarks.Api.Services;

namespace StudentMarks.Api.Controllers;

// [Authorize]: login is needed for every method.
[ApiController]
[Authorize]
[Route("api/students")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _service;

    public StudentsController(
        IStudentService service)
    {
        _service = service;
    }

    // GET api/students/1001
    // Teacher: any student.
    // Student: only their own roll number.
    [HttpGet("{rollNumber:int}")]
    public async Task<ActionResult<StudentResponse>>
        Get(int rollNumber)
    {
        if (!CanView(rollNumber))
        {
            return Forbid();
        }

        StudentResponse? student =
            await _service.GetAsync(rollNumber);

        if (student == null)
        {
            return StudentNotFound(rollNumber);
        }

        return Ok(student);
    }

    // PUT api/students/1001/marks
    // Teacher only.
    [Authorize(Roles = Roles.Teacher)]
    [HttpPut("{rollNumber:int}/marks")]
    public async Task<ActionResult<StudentResponse>>
        UpdateMarks(
            int rollNumber,
            UpdateMarksRequest request)
    {
        UpdateMarksResult result =
            await _service.UpdateMarksAsync(
                rollNumber, request);

        if (result.Error != null)
        {
            return Problem(
                statusCode: 400,
                title: "Wrong subject",
                detail: result.Error);
        }

        if (result.Student == null)
        {
            return StudentNotFound(rollNumber);
        }

        return Ok(result.Student);
    }

    private bool CanView(int rollNumber)
    {
        if (User.IsInRole(Roles.Teacher))
        {
            return true;
        }

        // The roll number comes from the login
        // cookie, so a student cannot change it.
        string? ownRollNumber =
            User.FindFirstValue(
                AuthController.RollNumberClaim);

        return ownRollNumber
            == rollNumber.ToString();
    }

    private ObjectResult StudentNotFound(
        int rollNumber)
    {
        return Problem(
            statusCode: 404,
            title: "Student not found",
            detail: "No student has roll number "
                + rollNumber + ".");
    }
}
