# 4. Services

Folder: `backend/StudentMarks.Api/Services`

A service has the business rules. It does not know
HTTP and it does not know SQL.

**A simple test:** if the school gives you the rule
("35 is pass"), it belongs in a service. If it is
about status codes, it belongs in a controller. If it
is about tables, it belongs in a repository.

## StudentService

- **What:** all rules about students.
- **Why:** the same rules work for the browser, a
  mobile app and Claude.

| Method             | What it does                 |
| ------------------ | ---------------------------- |
| GetAsync           | Student with total, result   |
| SearchAsync        | Corrects page, then searches |
| CreateAsync        | Student, login, password     |
| UpdateDetailsAsync | Name, age, city and so on    |
| DeleteAsync        | Student, login, history      |
| UpdateMarksAsync   | Checks the group, then saves |

**How BuildResponse works:**

1. Copy the details.
2. `AddSubject` for each subject. If the mark is null,
   the student does not have it, so skip it.
3. A `for` loop adds the total. One failed subject
   makes `passed = false`.
4. Percentage = `total * 100m / maxTotal`.

**Why `100m`?** In C#, `529 / 600` is **0**, because
both are `int`. The `m` makes it decimal.

**How CreateAsync works:** check the group, make a
random password, hash it, save student and login
together, return the password one time.

## PasswordService

- **What:** hash, check and create passwords.
- **Why separate:** two services need it. And tests
  can use a fast fake, because real hashing is slow on
  purpose.
- **How:** `PasswordHasher` is built in to ASP.NET
  Core. It adds a random **salt**, so two users with
  the same password get different hashes.
- `RandomNumberGenerator`, not `Random`: the numbers
  of `Random` can be guessed.

| Word       | Meaning                        |
| ---------- | ------------------------------ |
| Hashing    | One way. Cannot be turned back |
| Encryption | Two ways, with a key           |

Passwords are hashed, never encrypted.

## AuthService

- **What:** login, account lock, password change.
- **How CheckLoginAsync works:**
  1. Find the user. Not found: "Wrong user name or
     password."
  2. Is the account locked now? Stop.
  3. Wrong password: add 1 to the count. At 5, lock
     for 15 minutes.
  4. Correct: clear the count.
- **Why the same message for both errors?** If it says
  "user not found", an attacker learns which user
  names exist.
- **A weak point to know:** the lock message shows that
  the account exists. And someone can lock a teacher on
  purpose. Banks add a CAPTCHA or an SMS code.

## UserClaims

- **What:** makes the claims (facts) of a user: name,
  role, roll number.
- **Why:** the cookie and the JWT need the same
  claims. One method for both.

## JwtSettings and TokenService

- **What:** creates a JWT.
- See 07-login-and-security.md.

## MarksImportService

- **What:** updates marks from a CSV file.
- **Why:** a teacher has marks of 60 students in Excel.
- **How:**
  1. The first line must be the correct header.
  2. Read line by line. `StreamReader` does not load
     the whole file at once.
  3. `CheckLineAsync` checks one line: number of
     values, roll number, marks, group, and the same
     student two times.
  4. If there is **any** error, save nothing and return
     all errors with line numbers.
  5. If all is correct, save everything in one
     transaction.
- **Why show all errors at once?** The teacher corrects
  the file one time, not ten times.
- **Limits:** 1 MB and 500 students. Without limits,
  one big file can stop the server.
- **Known limit:** `Split(',')` does not understand
  commas inside quotes. Our file has only numbers, so
  it is fine. For names, use the CsvHelper package.

## AssistantTools and AssistantService

- **What:** answers a question with Claude.
- See 09-ask-claude.md.

## Logging

```csharp
_logger.LogWarning(
    "Wrong password for {UserName}",
    user.UserName);
```

- `{UserName}` is not string joining. Log tools can
  search by `UserName`. This is **structured logging**.
- Never write a password or a token in the log.

| Level       | Use it for                       |
| ----------- | -------------------------------- |
| Information | Normal event: student added      |
| Warning     | Strange, but works: wrong login  |
| Error       | Something failed: database down  |

## Interview questions

1. Why do we need a service layer?
2. Hashing and encryption: what is the difference?
3. What is a salt?
4. What is dependency injection? (The service gets its
   repositories in the constructor. It does not create
   them with `new`.)
5. How do you handle a file with 1 lakh rows?
