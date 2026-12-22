using Microsoft.AspNetCore.Mvc;
using StudentMarks.Api.Models;

namespace StudentMarks.Api.Controllers;

// Parent of all controllers. It changes a service
// error into the correct HTTP status code.
[ApiController]
public abstract class ApiControllerBase
    : ControllerBase
{
    protected string UserName
    {
        get { return User.Identity?.Name ?? ""; }
    }

    protected ActionResult Error<T>(
        ServiceResult<T> result)
    {
        int status = 500;

        switch (result.Error)
        {
            case ErrorType.Invalid:
                status = 400;
                break;
            case ErrorType.WrongLogin:
                status = 401;
                break;
            case ErrorType.NotFound:
                status = 404;
                break;
            case ErrorType.Conflict:
                status = 409;
                break;
            case ErrorType.Locked:
                status = 423;
                break;
            case ErrorType.Unavailable:
                status = 503;
                break;
        }

        return Problem(
            statusCode: status,
            detail: result.Message);
    }
}
