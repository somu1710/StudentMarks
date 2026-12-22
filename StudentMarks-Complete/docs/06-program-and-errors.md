# 6. Program.cs and errors

## Program.cs

- **What:** the start of the API.
- It has three parts:
  1. Services: which classes exist
  2. Authentication: how users log in
  3. Pipeline: what happens to each request

### Part 1: dependency injection

```csharp
builder.Services.AddScoped<
    IStudentService, StudentService>();
```

"When someone needs `IStudentService`, create a
`StudentService`."

| Lifetime  | One object for       | Example         |
| --------- | -------------------- | --------------- |
| Transient | Every time           | HttpClient use  |
| Scoped    | One request          | StudentService  |
| Singleton | The whole app        | PasswordService |

**Rule:** a singleton must not use a scoped class. The
scoped one would live forever.

### AddHttpClient

- **What:** creates `HttpClient` for the Claude API.
- **Why not `new HttpClient()`?** Each new one keeps a
  network connection open for some time. With many
  requests the server has no free connections.

### Part 3: the pipeline

Each request goes through these lines, from top to
bottom. Each line is a **middleware**.

```
UseExceptionHandler    catch all errors
UseAuthentication      who is this?
UseAuthorization       is it allowed?
MapControllers         run our method
```

**Order matters.** If authorization is before
authentication, nobody is known, so everyone gets 401.

### Development and production

`isDevelopment` changes some things:

| Thing          | Your computer    | Real server    |
| -------------- | ---------------- | -------------- |
| React files    | From Vite        | From wwwroot   |
| HTTPS          | Not needed       | Always         |
| JWT key        | Random           | Must be set    |
| Error details  | Shown            | Hidden         |

## appsettings.json

- Connection string, Claude model, log levels.
- **Never put a password or an API key here.** The file
  goes to Git. Use user secrets on your computer and
  environment variables on the server.

## launchSettings.json

Only for Visual Studio: address, environment and
"open the browser". It is not used on the server.

## StudentMarks.Api.csproj

- The packages:
  - `JwtBearer`: checks a JWT
  - `SpaProxy`: F5 also starts React
  - `SqlClient`: talks to SQL Server
- The target `BuildReact`: when you publish, it builds
  React and copies the files to `wwwroot`.

## GlobalExceptionHandler

- **What:** catches every error that nobody else
  caught.
- **Why:** without it, you need `try` and `catch` in
  every controller method.
- **How:** it uses the interface `IExceptionHandler`.
  1. Write the full error in the log
  2. `SqlException`: 503, "The database has a problem"
  3. Everything else: 500
  4. On your computer, also show the real message

**Why hide the message in production?** "Invalid column
name 'PasswordHash'" tells an attacker about your
tables.

**You have seen why this helps.** Before, the page only
said "Cannot reach the marks server". Now it says
which column is missing.

## Three ways to handle a problem

| Problem             | How we handle it        |
| ------------------- | ----------------------- |
| Mark is 101         | `[Range]`, 400          |
| Roll number exists  | `ServiceResult`, 409    |
| Database is down    | Exception handler, 503  |

## Interview questions

1. Transient, Scoped, Singleton: what is the
   difference?
2. What is middleware? Why does order matter?
3. How do you handle exceptions in one place?
4. Where do you keep secrets?
5. Why use IHttpClientFactory?
