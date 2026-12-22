# 5. Controllers

Folder: `backend/StudentMarks.Api/Controllers`

A controller connects HTTP with a service. It does
three things only:

1. Read the request
2. Call the service
3. Return a status code and JSON

If a controller has a long `if` about marks, move it
to the service. This is called a **thin controller**.

## All addresses

| Method | URL                        | Who      |
| ------ | -------------------------- | -------- |
| POST   | /api/auth/login            | Everyone |
| POST   | /api/auth/token            | Everyone |
| POST   | /api/auth/logout           | Everyone |
| GET    | /api/auth/me               | Logged in|
| PUT    | /api/auth/password         | Logged in|
| GET    | /api/students              | Teacher  |
| GET    | /api/students/1001         | Teacher, or 1001 |
| POST   | /api/students              | Teacher  |
| PUT    | /api/students/1001         | Teacher  |
| DELETE | /api/students/1001         | Teacher  |
| PUT    | /api/students/1001/marks   | Teacher  |
| GET    | /api/students/1001/history | Teacher  |
| GET    | /api/dashboard             | Teacher  |
| POST   | /api/marks/import          | Teacher  |
| POST   | /api/assistant             | Teacher  |

## Status codes we use

| Code | Meaning                              |
| ---- | ------------------------------------ |
| 200  | OK, with data                        |
| 201  | Created a new student                |
| 204  | OK, no data to send                  |
| 400  | A value is wrong                     |
| 401  | Who are you? Log in first            |
| 403  | I know you, but you are not allowed  |
| 404  | Not found                            |
| 409  | Conflict: roll number already exists |
| 423  | Locked: too many wrong passwords     |
| 500  | Our code has a problem               |
| 503  | Database or Claude is not available  |

**401 and 403** is a common interview question. 401:
no login. 403: logged in, but not allowed.

## ApiControllerBase

- **What:** the parent of all controllers.
- **Why:** every controller must change an `ErrorType`
  to a status code. Write it once.
- **How:** `Error(result)` has a `switch`. `Problem()`
  returns **ProblemDetails**, a standard JSON format
  for errors. React reads the `detail` field.

## AuthController

- **Login:** checks the password, then `SignInAsync`
  gives the cookie.
- **CreateToken:** the same check, but returns a JWT.
- **Me:** React calls it when the page opens, to know
  who is logged in.
- **ChangePassword:** the user name comes from the
  login, **not** from the request. If it came from the
  request, a student could change the password of the
  teacher.

## StudentsController

- `[Authorize]` on the class: login is needed for all.
- `[Authorize(Roles = Roles.Teacher)]` on a method:
  teacher only.
- **CanView:** a student can open only their own roll
  number. It compares with the roll number in the
  cookie. Without it, student 1002 could type
  `/api/students/1001` and see the marks of 1001. This
  attack is called **IDOR** and is very common.
- **Create** returns `CreatedAtAction`: status 201 and
  the address of the new student.

## DashboardController, MarksController, AssistantController

File: `TeacherControllers.cs`

- Three small classes for the teacher.
- `MarksController.Import` gets an `IFormFile`.
  `[RequestSizeLimit]` stops files over 1 MB.
- It returns 200 also when the CSV has errors, because
  the request itself worked. The page shows the list.

**Why does DashboardController use the repository
directly?** There is no business rule between them. A
service that only passes the call adds no value.

## Interview questions

1. 401 and 403: what is the difference?
2. PUT and POST: what is the difference? (PUT two times
   gives the same result. POST two times creates two.)
3. What is ProblemDetails?
4. `[FromQuery]`, `[FromBody]`, `[FromRoute]`?
5. How do you stop a user from reading the data of
   another user?
