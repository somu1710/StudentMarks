# 2. Models

Folder: `backend/StudentMarks.Api/Models`

A model is a class that only carries data. There are
three kinds:

| Kind     | Job                         | Example            |
| -------- | --------------------------- | ------------------ |
| Entity   | One row of a table          | Student            |
| Request  | Data that comes from React  | UpdateMarksRequest |
| Response | Data that goes to React     | StudentResponse    |

**Why not one class for everything?**

- `User` has `PasswordHash`. If we send `User` to
  React, everyone can see the hash. `UserResponse`
  does not have it.
- `StudentDetailsRequest` has no roll number. So
  nobody can change the roll number by sending one.

Request and response classes are also called **DTOs**
(Data Transfer Objects).

## Student.cs

**Student**
- What: one row of `dbo.Students`.
- Why: the repository fills it, the service reads it.
- How: `int? Biology` can be null, because a Computer
  Maths student does not have it.

## StudentRequests.cs

**StudentDetailsRequest**
- What: name, age, city, blood group, attendance.
- Why: for the "Edit details" form.
- How: `[Required]`, `[Range]` and
  `[RegularExpression]` check the values. If one is
  wrong, `[ApiController]` answers **400** before our
  code runs.

**CreateStudentRequest**
- What: the same details, plus roll number, group and
  marks.
- Why: for the "Add student" form.
- How: it uses **inheritance**
  (`: StudentDetailsRequest`), so the common fields
  are written once.

**CreateStudentResponse**
- What: user name and temporary password.
- Why: the teacher must give the password to the
  student. It is sent one time and never stored.

## StudentList.cs

**StudentQuery**
- What: the filters from the URL.
- Why: one object is easier than six parameters.
- How: `[FromQuery]` fills it from
  `?search=arun&page=2`.
- Lesson from testing: `string?` is needed. With a
  plain `string`, an empty filter gave 400
  "The Group field is required".

**StudentListItem**
- What: one line of the class list.
- Why: the list does not need all 16 columns. Less
  data is faster.

**StudentPage**
- What: the students of one page, and the total count.
- Why: React needs the count for "Page 1 of 3".

## Marks.cs

**MarksRow** - new marks of one student. The CSV
upload makes a list of these.

**MarkChange** - one row of `dbo.MarksHistory`.

**SubjectMatch** - a student found by the mark in one
subject. Used by the Ask feature.

**ImportResult** - how many students were updated, or
the list of errors in the CSV file.

## Dashboard.cs

**Dashboard**, **GroupSummary**, **Topper** - one
class for each result of the stored procedure.

## StudentResponse.cs

**StudentResponse**
- What: everything the result page shows, with total,
  percentage and pass or fail.
- Why: React must not calculate the result. The rule
  is in one place, the service.

**SubjectMark**
- What: one line of the marks table.
- How: `Code` has the same name as the field in
  `UpdateMarksRequest`. So React can send it back.

## UpdateMarksRequest.cs

**UpdateMarksRequest**
- What: the new marks.
- Why `int?` and not `int`? If "maths" is missing in
  the JSON, a plain `int` becomes **0** and overwrites
  the real mark. With `int?` and `[Required]` we get
  400.

## User.cs

**User** - one row of `dbo.Users`.

**Roles**
- What: the constants "Teacher" and "Student".
- Why: if you write "Techer" by mistake in a string,
  the compiler does not see it. With
  `Roles.Techer` you get a compile error.

## LoginRequest, UserResponse, AccountRequests

**LoginRequest** - user name and password.

**UserResponse** - user name, role, roll number.

**ChangePasswordRequest** - current and new password.
At least 8 characters.

**TokenResponse** - the JWT and when it expires.

**AskRequest**, **AskResponse** - a question to
Claude and the answer.

## ServiceResult.cs

**ErrorType** (enum) and **ServiceResult&lt;T&gt;**
- What: a box. It has a value, or an error type with
  a message.
- Why not throw an exception? "Roll number already
  exists" is a normal case, not a failure. Exceptions
  are slow and easy to forget. With a result, the
  method signature tells you that it can fail.
- How: `T` is a **generic** type. The same class works
  for `StudentResponse`, `User`, `string` and `bool`.

```csharp
return ServiceResult<User>.Fail(
    ErrorType.WrongLogin,
    "Wrong user name or password.");
```

The setters are `private`. So nobody outside can make
a box with a value **and** an error.

## SubjectRules.cs

**SubjectRules** (static)
- What: subject names, pass mark, maximum mark and the
  group check.
- Why: the service, the CSV upload and the repository
  need the same rules. One place, no copy.
- Why static: it has no data that changes. We do not
  need an object.

## Interview questions

1. What is a DTO? Why not return the entity?
2. `int` and `int?`: what is the difference?
3. What does `[ApiController]` do for validation?
4. What is a generic class? Give an example.
5. Exception or result object: when do you use each?
