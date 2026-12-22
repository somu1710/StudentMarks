using System.Text.Json;
using System.Text.Json.Nodes;
using StudentMarks.Api.Models;
using StudentMarks.Api.Repositories;

namespace StudentMarks.Api.Services;

public interface IAssistantTools
{
    JsonArray GetDefinitions();

    Task<string> RunAsync(
        string name,
        JsonNode? input);
}

// The tools that Claude may use. All of them only
// read data. Claude cannot change a mark.
public class AssistantTools : IAssistantTools
{
    // Claude reads this text to know which tools
    // exist and which values each tool needs.
    private const string Definitions = """
    [
      {
        "name": "search_students",
        "description": "List students with total and pass or fail. All filters are optional.",
        "input_schema": {
          "type": "object",
          "properties": {
            "search": {
              "type": "string",
              "description": "Part of a name or city"
            },
            "group": {
              "type": "string",
              "enum": ["Computer Maths", "Maths Biology"]
            },
            "result": {
              "type": "string",
              "enum": ["pass", "fail"]
            }
          }
        }
      },
      {
        "name": "get_student",
        "description": "All details and marks of one student.",
        "input_schema": {
          "type": "object",
          "properties": {
            "roll_number": { "type": "integer" }
          },
          "required": ["roll_number"]
        }
      },
      {
        "name": "find_by_mark",
        "description": "Students whose mark in one subject is between minimum and maximum. The pass mark is 35, so failed means 0 to 34.",
        "input_schema": {
          "type": "object",
          "properties": {
            "subject": {
              "type": "string",
              "enum": ["Tamil", "English", "Maths", "Physics", "Chemistry", "ComputerScience", "Biology"]
            },
            "minimum": { "type": "integer" },
            "maximum": { "type": "integer" }
          },
          "required": ["subject", "minimum", "maximum"]
        }
      },
      {
        "name": "get_dashboard",
        "description": "Class summary: pass count, averages, groups and first 5 ranks.",
        "input_schema": {
          "type": "object",
          "properties": {}
        }
      }
    ]
    """;

    private readonly IStudentService _students;
    private readonly IMarksRepository _marks;
    private readonly IDashboardRepository _dashboard;

    public AssistantTools(
        IStudentService students,
        IMarksRepository marks,
        IDashboardRepository dashboard)
    {
        _students = students;
        _marks = marks;
        _dashboard = dashboard;
    }

    public JsonArray GetDefinitions()
    {
        return JsonNode.Parse(Definitions)!.AsArray();
    }

    // Runs one tool. Returns the answer as JSON.
    public async Task<string> RunAsync(
        string name,
        JsonNode? input)
    {
        if (name == "search_students")
        {
            var query = new StudentQuery();

            query.Search =
                (string?)input?["search"];
            query.Group =
                (string?)input?["group"];
            query.Result =
                (string?)input?["result"];
            query.PageSize = 50;

            return ToJson(
                await _students.SearchAsync(query));
        }

        if (name == "get_student")
        {
            int rollNumber =
                (int?)input?["roll_number"] ?? 0;

            ServiceResult<StudentResponse> result =
                await _students.GetAsync(rollNumber);

            if (!result.Success)
            {
                return result.Message;
            }

            return ToJson(result.Value);
        }

        if (name == "find_by_mark")
        {
            string subject =
                (string?)input?["subject"] ?? "";
            int minimum =
                (int?)input?["minimum"] ?? 0;
            int maximum =
                (int?)input?["maximum"] ?? 100;

            return ToJson(await _marks.FindAsync(
                subject, minimum, maximum));
        }

        if (name == "get_dashboard")
        {
            return ToJson(
                await _dashboard.GetAsync());
        }

        throw new ArgumentException(
            "Unknown tool: " + name);
    }

    private static string ToJson(object? value)
    {
        return JsonSerializer.Serialize(value);
    }
}
