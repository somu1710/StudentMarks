using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentMarks.Api.Models;
using StudentMarks.Api.Repositories;
using StudentMarks.Api.Services;

namespace StudentMarks.Api.Controllers;

// Teacher: everything.
// Student: only GET of their own roll number.
[Authorize]
[Route("api/students")]
public class StudentsController : ApiControllerBase
{
    private readonly IStudentService _students;
    private readonly IMarksRepository _marks;

    public StudentsController(
        IStudentService students,
        IMarksRepository marks)
    {
        _students = students;
        _marks = marks;
    }

    // GET api/students?search=arun&page=2
    [Authorize(Roles = Roles.Teacher)]
    [HttpGet]
    public async Task<ActionResult<StudentPage>>
        Search([FromQuery] StudentQuery query)
    {
        return Ok(
            await _students.SearchAsync(query));
    }

    // GET api/students/1001
    [HttpGet("{rollNumber:int}")]
    public async Task<ActionResult<StudentResponse>>
        Get(int rollNumber)
    {
        if (!CanView(rollNumber))
        {
            return Forbid();
        }

        ServiceResult<StudentResponse> result =
            await _students.GetAsync(rollNumber);

        if (!result.Success)
        {
            return Error(result);
        }

        return Ok(result.Value);
    }

    // POST api/students
    [Authorize(Roles = Roles.Teacher)]
    [HttpPost]
    public async
        Task<ActionResult<CreateStudentResponse>>
        Create(CreateStudentRequest request)
    {
        ServiceResult<CreateStudentResponse> result =
            await _students.CreateAsync(request);

        if (!result.Success)
        {
            return Error(result);
        }

        // 201 Created, with the address
        // of the new student.
        return CreatedAtAction(
            nameof(Get),
            new { rollNumber = request.RollNumber },
            result.Value);
    }

    // PUT api/students/1001
    [Authorize(Roles = Roles.Teacher)]
    [HttpPut("{rollNumber:int}")]
    public async Task<ActionResult<StudentResponse>>
        UpdateDetails(
            int rollNumber,
            StudentDetailsRequest request)
    {
        ServiceResult<StudentResponse> result =
            await _students.UpdateDetailsAsync(
                rollNumber, request);

        if (!result.Success)
        {
            return Error(result);
        }

        return Ok(result.Value);
    }

    // DELETE api/students/1001
    [Authorize(Roles = Roles.Teacher)]
    [HttpDelete("{rollNumber:int}")]
    public async Task<IActionResult> Delete(
        int rollNumber)
    {
        ServiceResult<bool> result =
            await _students.DeleteAsync(rollNumber);

        if (!result.Success)
        {
            return Error(result);
        }

        return NoContent();
    }

    // PUT api/students/1001/marks
    [Authorize(Roles = Roles.Teacher)]
    [HttpPut("{rollNumber:int}/marks")]
    public async Task<ActionResult<StudentResponse>>
        UpdateMarks(
            int rollNumber,
            UpdateMarksRequest request)
    {
        ServiceResult<StudentResponse> result =
            await _students.UpdateMarksAsync(
                rollNumber, request, UserName);

        if (!result.Success)
        {
            return Error(result);
        }

        return Ok(result.Value);
    }

    // GET api/students/1001/history
    [Authorize(Roles = Roles.Teacher)]
    [HttpGet("{rollNumber:int}/history")]
    public async Task<ActionResult<List<MarkChange>>>
        GetHistory(int rollNumber)
    {
        return Ok(await _marks
            .GetHistoryAsync(rollNumber));
    }

    private bool CanView(int rollNumber)
    {
        if (User.IsInRole(Roles.Teacher))
        {
            return true;
        }

        // The roll number comes from the cookie or
        // the token, so a student cannot change it.
        string? ownRollNumber = User.FindFirstValue(
            UserClaims.RollNumber);

        return ownRollNumber
            == rollNumber.ToString();
    }
}
