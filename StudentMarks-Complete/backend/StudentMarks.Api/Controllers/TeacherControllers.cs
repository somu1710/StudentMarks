using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentMarks.Api.Models;
using StudentMarks.Api.Repositories;
using StudentMarks.Api.Services;

namespace StudentMarks.Api.Controllers;

// Three small controllers. Teacher only.

// GET api/dashboard
[Authorize(Roles = Roles.Teacher)]
[Route("api/dashboard")]
public class DashboardController : ApiControllerBase
{
    private readonly IDashboardRepository _dashboard;

    public DashboardController(
        IDashboardRepository dashboard)
    {
        _dashboard = dashboard;
    }

    [HttpGet]
    public async Task<ActionResult<Dashboard>> Get()
    {
        return Ok(await _dashboard.GetAsync());
    }
}

// POST api/marks/import (CSV file)
[Authorize(Roles = Roles.Teacher)]
[Route("api/marks")]
public class MarksController : ApiControllerBase
{
    private const int OneMegabyte = 1024 * 1024;

    private readonly IMarksImportService _import;

    public MarksController(
        IMarksImportService import)
    {
        _import = import;
    }

    [HttpPost("import")]
    [RequestSizeLimit(OneMegabyte)]
    public async Task<ActionResult<ImportResult>>
        Import(IFormFile file)
    {
        await using Stream stream =
            file.OpenReadStream();

        ImportResult result =
            await _import.ImportAsync(
                stream, UserName);

        // 200 also when the file has errors: the
        // page shows them line by line.
        return Ok(result);
    }
}

// POST api/assistant (question to Claude)
[Authorize(Roles = Roles.Teacher)]
[Route("api/assistant")]
public class AssistantController : ApiControllerBase
{
    private readonly IAssistantService _assistant;

    public AssistantController(
        IAssistantService assistant)
    {
        _assistant = assistant;
    }

    [HttpPost]
    public async Task<ActionResult<AskResponse>>
        Ask(AskRequest request)
    {
        ServiceResult<string> result =
            await _assistant.AskAsync(
                request.Question);

        if (!result.Success)
        {
            return Error(result);
        }

        var response = new AskResponse();
        response.Answer = result.Value!;

        return Ok(response);
    }
}
