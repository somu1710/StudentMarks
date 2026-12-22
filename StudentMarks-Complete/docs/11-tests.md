# 11. Unit tests

Folder: `backend/StudentMarks.Tests`

A unit test is a small method that calls your code and
checks the answer. There are 31 test cases, and they
run in seconds.

**Why?** You change the pass rule next month. The tests
tell you at once if something else broke.

## Run them

Visual Studio: **Test**, then **Run All Tests**.

## The shape of a test

```csharp
[Fact]
public async Task Get_UnknownRollNumber()
{
    // Act
    var result =
        await _service.GetAsync(9999);

    // Assert
    Assert.Equal(
        ErrorType.NotFound, result.Error);
}
```

- **Arrange:** prepare data
- **Act:** call one method
- **Assert:** check the result

| Attribute      | Meaning                      |
| -------------- | ---------------------------- |
| `[Fact]`       | One test                     |
| `[Theory]`     | One test with many values    |
| `[InlineData]` | The values                   |

The pass mark test uses 34, 35 and 36. Test the limit
and one step on each side. Most bugs are there, for
example `>` instead of `>=`.

## Fakes.cs

- **What:** classes that act like the real ones, but
  keep data in memory.
- **Why:** a test must not need SQL Server. A test that
  needs a database is slow, and it fails when the
  database is off.

| Fake                  | Instead of          |
| --------------------- | ------------------- |
| FakeStudentRepository | dbo.Students        |
| FakeMarksRepository   | dbo.MarksHistory    |
| FakeUserRepository    | dbo.Users           |
| FakePasswordService   | Slow real hashing   |
| FakeClock             | The real time       |

This works because the services use **interfaces**.
Many companies use the package **Moq** to make fakes.
We wrote them by hand, so you can see how they work.

**FakeClock:** the account lock is 15 minutes. The test
does not wait. It moves the clock:

```csharp
_clock.Now = _clock.Now.AddMinutes(16);
```

This is why `AuthService` uses `TimeProvider` and not
`DateTime.UtcNow`.

## The test files

**StudentServiceTests** - total, percentage, pass
limit, last subject, wrong subject, new student, page
number.

**AuthServiceTests** - login, same message for both
errors, lock after 5, no lock after 4, unlock after 15
minutes, password change.

**MarksImportServiceTests** - correct file, six kinds
of wrong lines, "one error saves nothing", same student
two times, wrong header.

## What unit tests do not find

They do not test SQL, JSON or the browser. Example: an
empty filter gave status 400 in this app. All unit
tests were green. Only a test in the browser found it.
So you need both:

| Kind        | Tests                    | Speed  |
| ----------- | ------------------------ | ------ |
| Unit        | One class                | Fast   |
| Integration | API with a database      | Slower |
| End to end  | The browser, like a user | Slow   |

## Your turn

Write these three tests:

1. A CSV file with only the header gives an error.
2. `CreateAsync` for Maths Biology with a Computer
   Science mark gives `Invalid`.
3. A user name with spaces around it can log in.

## Interview questions

1. What is Arrange, Act, Assert?
2. Why do we use fakes or mocks?
3. How do you test code that depends on time?
4. Unit test and integration test: what is the
   difference?
