# Public exam results: complete version

AVM Matriculation School, 12th standard. The names
and marks are made up for learning.

- Database: SQL Server
- Backend: C#, ASP.NET Core Web API (.NET 10)
- Frontend: React (Vite)

## What it can do

| Role    | Can do                                     |
| ------- | ------------------------------------------ |
| Teacher | Class list, dashboard, add, edit, delete,  |
|         | update marks, upload CSV, ask Claude       |
| Student | See and print only their own result        |
| Both    | Log in, change password                    |

## Run it

1. In SSMS, open `database/Setup.sql`, click on an
   empty line and press F5. You should see 20
   students and 21 users. It upgrades your old
   database and keeps your data.
2. Close the old StudentMarks solution. Both
   versions use the same ports.
3. Open `backend/StudentMarks.slnx` in Visual
   Studio and press F5. The first start is slow
   because it installs the React packages.

The sample user names and passwords are at the top
of `Setup.sql`.

If you use another SQL Server, change `Server=` in
`backend/StudentMarks.Api/appsettings.json`.

## Run the unit tests

In Visual Studio: Test, then Run All Tests.

## Learn it

Start with `docs/00-start-here.md`.

## Before real use

- Replace all sample passwords
- Set `Jwt:Key` and use HTTPS (docs/10-azure.md)
- Get permission before you send real student data
  to an AI service
