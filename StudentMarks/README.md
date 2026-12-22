# Public exam results (12th standard)

AVM Matriculation School, 20 sample students.
The names and marks are made up for learning.

| Role    | Can do                             |
| ------- | ---------------------------------- |
| Teacher | View any student, update marks     |
| Student | View only their own marks          |

- Database: SQL Server
- Backend: C#, ASP.NET Core Web API (.NET 10)
- Frontend: React (Vite)

## You need

- SQL Server (or LocalDB) and SSMS
- Visual Studio with .NET 10
- Node.js 22.12 or later

## Step 1: Database

Open `database/Setup.sql` in SSMS. Click on an
empty line so nothing is highlighted, and press
F5. It creates or upgrades everything. You should
see 20 students and 21 users.

The sample user names and passwords are at the
top of `Setup.sql`.

`StudentMarks.sql` and `Users.sql` are the old
scripts. You can delete them.

Check the server name in
`backend/StudentMarks.Api/appsettings.json`.

| Your SQL Server | Server value               |
| --------------- | -------------------------- |
| LocalDB         | `(localdb)\\MSSQLLocalDB`  |
| Default         | `localhost`                |
| Express         | `localhost\\SQLEXPRESS`    |

The double backslash is needed in JSON.

## Step 2: Run

Open `backend/StudentMarks.slnx` in Visual Studio
and press F5. It starts the API and React, then
opens http://localhost:5173.

## API

| Method | URL                        | Who          |
| ------ | -------------------------- | ------------ |
| POST   | /api/auth/login            | Everyone     |
| POST   | /api/auth/logout           | Everyone     |
| GET    | /api/auth/me               | Logged in    |
| GET    | /api/students/{roll}       | Teacher, or  |
|        |                            | that student |
| PUT    | /api/students/{roll}/marks | Teacher      |

- 400: a value is missing or not valid, or the
  subject does not match the group
- 401: not logged in, or wrong password
- 403: logged in, but not allowed
- 404: roll number does not exist

## How login works

```
LoginForm (React)
  -> AuthController  (creates the cookie)
  -> AuthService     (checks password hash)
  -> UserRepository  (reads dbo.Users)
```

After login the browser sends the cookie with
every request. `[Authorize]` checks it before the
controller method runs.

## Rules

- 6 subjects, 100 marks each, total 600
- Tamil, English, Maths, Physics and Chemistry
  are common. The last subject is by group:

| Roll number  | Group          | Subject          |
| ------------ | -------------- | ---------------- |
| 1001 to 1010 | Computer Maths | Computer Science |
| 1011 to 1020 | Maths Biology  | Biology          |

- Pass mark is 35 in every subject
  (`PassMark` in `StudentService.cs`)
- Login ends after 60 minutes of no use
  (`ExpireTimeSpan` in `Program.cs`)

## Before real use

- Replace all sample passwords
- Use HTTPS
- Lock the login after many wrong passwords
