using System.Text.Json.Nodes;
using StudentMarks.Api.Models;

namespace StudentMarks.Api.Services;

public interface IAssistantService
{
    Task<ServiceResult<string>> AskAsync(
        string question);
}

// Answers a question in plain English.
//
// 1. Send the question and the tools to Claude
// 2. Claude asks us to run a tool
// 3. We run it and send the result back
// 4. Repeat until Claude gives the answer
//
// This loop is called an agent loop.
public class AssistantService : IAssistantService
{
    private const int MaxTurns = 6;

    private const string Instructions =
        "You help a teacher with 12th standard "
        + "exam results. Use the tools to get "
        + "facts. Never guess a mark or a name. "
        + "Answer in short plain text without "
        + "markdown. If the question is not about "
        + "these results, say so.";

    private readonly HttpClient _http;
    private readonly IAssistantTools _tools;
    private readonly ILogger<AssistantService>
        _logger;
    private readonly string _apiKey;
    private readonly string _model;

    public AssistantService(
        HttpClient http,
        IAssistantTools tools,
        IConfiguration config,
        ILogger<AssistantService> logger)
    {
        _http = http;
        _tools = tools;
        _logger = logger;
        _apiKey = config["Anthropic:ApiKey"] ?? "";
        _model = config["Anthropic:Model"] ?? "";
    }

    public async Task<ServiceResult<string>>
        AskAsync(string question)
    {
        if (_apiKey == "")
        {
            return Unavailable(
                "Ask is not set up yet. Add your "
                + "Claude API key. See "
                + "docs/09-ask-claude.md.");
        }

        var messages = new JsonArray();
        messages.Add(
            CreateMessage("user", question));

        for (int turn = 0; turn < MaxTurns; turn++)
        {
            JsonNode? reply =
                await SendAsync(messages);

            if (reply == null)
            {
                return Unavailable(
                    "Claude did not answer. Check "
                    + "the API key and try again.");
            }

            JsonArray content =
                reply["content"]!.AsArray();

            // No more tools needed: this is
            // the final answer.
            if ((string?)reply["stop_reason"]
                != "tool_use")
            {
                return ServiceResult<string>.Ok(
                    ReadText(content));
            }

            messages.Add(CreateMessage(
                "assistant", content.DeepClone()));

            messages.Add(CreateMessage(
                "user",
                await RunToolsAsync(content)));
        }

        return Unavailable(
            "The question needs too many steps. "
            + "Ask a smaller question.");
    }

    private async Task<JsonNode?> SendAsync(
        JsonArray messages)
    {
        var body = new JsonObject();

        body["model"] = _model;
        body["max_tokens"] = 1024;
        body["system"] = Instructions;
        body["tools"] = _tools.GetDefinitions();
        body["messages"] = messages.DeepClone();

        using var request = new HttpRequestMessage(
            HttpMethod.Post, "v1/messages");

        request.Headers.Add("x-api-key", _apiKey);
        request.Headers.Add(
            "anthropic-version", "2023-06-01");
        request.Content = JsonContent.Create(body);

        try
        {
            using HttpResponseMessage response =
                await _http.SendAsync(request);

            string text = await response.Content
                .ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError(
                    "Claude API error {Status}: "
                    + "{Body}",
                    (int)response.StatusCode,
                    text);
                return null;
            }

            return JsonNode.Parse(text);
        }
        catch (Exception error)
            when (error is HttpRequestException
               || error is TaskCanceledException)
        {
            _logger.LogError(error,
                "Cannot reach the Claude API");
            return null;
        }
    }

    // Claude can ask for more than one tool at a
    // time. Each one needs its own result.
    private async Task<JsonArray> RunToolsAsync(
        JsonArray content)
    {
        var results = new JsonArray();

        for (int i = 0; i < content.Count; i++)
        {
            JsonNode block = content[i]!;

            if ((string?)block["type"] != "tool_use")
            {
                continue;
            }

            string name =
                (string?)block["name"] ?? "";

            _logger.LogInformation(
                "Claude runs {Tool}", name);

            var result = new JsonObject();

            result["type"] = "tool_result";
            result["tool_use_id"] =
                (string?)block["id"];

            try
            {
                result["content"] =
                    await _tools.RunAsync(
                        name, block["input"]);
            }
            catch (Exception error)
                when (error is ArgumentException
                   || error is FormatException
                   || error
                       is InvalidOperationException)
            {
                // Claude reads the error and can
                // try again with a better value.
                result["content"] = error.Message;
                result["is_error"] = true;
            }

            results.Add(result);
        }

        return results;
    }

    private static JsonObject CreateMessage(
        string role,
        JsonNode content)
    {
        var message = new JsonObject();
        message["role"] = role;
        message["content"] = content;
        return message;
    }

    private static string ReadText(JsonArray content)
    {
        string text = "";

        for (int i = 0; i < content.Count; i++)
        {
            JsonNode block = content[i]!;

            if ((string?)block["type"] == "text")
            {
                text = text + (string?)block["text"];
            }
        }

        if (text == "")
        {
            return "Claude gave no answer. "
                + "Ask in a different way.";
        }

        return text;
    }

    private static ServiceResult<string> Unavailable(
        string message)
    {
        return ServiceResult<string>.Fail(
            ErrorType.Unavailable, message);
    }
}
