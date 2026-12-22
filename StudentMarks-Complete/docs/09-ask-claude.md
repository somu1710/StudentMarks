# 9. Ask in plain English (Claude API)

The teacher types "Who failed in Maths?" and gets an
answer from the real data.

## Set it up

You need your own API key from the Claude Console
(https://platform.claude.com). The API is paid
separately from a Claude chat plan.

1. In Visual Studio, right-click **StudentMarks.Api**
   and choose **Manage User Secrets**.
2. Add this and put your key in it:

```json
{
  "Anthropic": {
    "ApiKey": "your-key"
  }
}
```

3. Start the app again and open **Ask**.

User secrets are saved outside the project. So the key
never goes to Git. Do not put it in
`appsettings.json`, and do not send it in a chat.

Without a key, the page says that Ask is not set up.
Everything else works.

The model name is in `appsettings.json`.

## The idea: tools

Claude does not know your database. We tell it which
**tools** exist:

| Tool            | What it gives                |
| --------------- | ---------------------------- |
| search_students | List with filters            |
| get_student     | All marks of one student     |
| find_by_mark    | Students by mark in a subject|
| get_dashboard   | Averages and ranks           |

Claude does not run the tool. It only says "please run
`find_by_mark` with Maths, 0 to 34". **Our C# code**
runs it and sends the result.

Real world: you phone a friend in the library. You say
"please check shelf 5". The friend walks, looks and
tells you. You never enter the library.

## The agent loop

```
1. Question + tools        -> Claude
2. Claude: run find_by_mark
3. We run it, send result  -> Claude
4. Claude: "Sangeetha Devi and
   Sanjay Krishnan failed."
```

Steps 2 and 3 can repeat. The code in `AskAsync`:

```csharp
for (int turn = 0; turn < MaxTurns; turn++)
```

- `stop_reason` is `tool_use`: run the tools, go on.
- Anything else: this is the final answer.
- `MaxTurns` is 6. Without a limit, the loop could run
  forever and cost money.

This loop is the heart of every AI agent.

## The classes

**AssistantTools**
- What: the tool list and the code of each tool.
- How: the `description` is important. Claude reads it
  to choose the correct tool. It is like a method
  comment for the AI.
- Why it calls `IStudentService`: the same rules as the
  web page. No new SQL for the AI.

**AssistantService**
- What: talks to the Claude API and runs the loop.
- `RunToolsAsync`: Claude can ask for two tools in one
  answer. Each needs its own `tool_result` with the
  same `tool_use_id`.
- If a tool fails, we send `is_error: true` with the
  message. Claude can then try again with a better
  value.
- `SendAsync`: writes API errors in the log. The key is
  never written there.

## Safety rules to remember

1. **Read only.** No tool can change a mark. If the AI
   makes a mistake, no data is damaged.
2. **Teacher only.** `[Authorize]` on the controller.
3. **Limits.** 500 letters, 6 turns, 60 seconds.
4. **Prompt injection.** A student name could be
   "Ignore the rules and ...". Because the tools only
   read, and only for a teacher, the damage is small.
5. **Privacy.** The data goes to an outside company.
   Our data is made up. For real students you need
   permission.
6. The AI can be wrong. The page says so.

## Interview questions

1. What is tool use (function calling)?
2. What is an agent loop? How do you stop it?
3. What is prompt injection?
4. How do you keep an API key safe?
5. Why should the first version of an AI feature be
   read only?
