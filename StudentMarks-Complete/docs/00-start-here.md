# Start here

These documents explain every class, the database
and the React code. For each one you get three
answers:

- **What** is it?
- **Why** did we include it?
- **How** does it work?

## Read in this order

| File                      | About                   |
| ------------------------- | ----------------------- |
| 01-database.md            | Tables, view, procedure |
| 02-models.md              | Data classes            |
| 03-repositories.md        | SQL from C#             |
| 04-services.md            | Business rules          |
| 05-controllers.md         | HTTP addresses          |
| 06-program-and-errors.md  | Startup, errors         |
| 07-login-and-security.md  | Cookie, JWT, passwords  |
| 08-frontend.md            | React                   |
| 09-ask-claude.md          | Claude API, agent loop  |
| 10-azure.md               | Publish and deploy      |
| 11-tests.md               | Unit tests              |

Then do the homework: `Homework - Library App.docx`.

## The whole app in one picture

Think of a restaurant.

```
Browser (React)          the customer
   |  HTTP, JSON
Controller               the waiter
   |
Service                  the chef
   |
Repository               the store keeper
   |  SQL
SQL Server               the store room
```

- The waiter does not cook.
- The chef does not go to the store room.
- Each layer talks only to the next layer.

**Why layers?** When one thing changes, only one
place changes. A new pass mark changes one line in
`SubjectRules.cs`. No controller and no SQL query
in a repository changes. (The view also has the 35.
See 01-database.md.)

## Follow one request

The teacher changes Maths from 31 to 40 for 1006.

1. `MarksTable.jsx` checks that 40 is a whole
   number from 0 to 100.
2. `api.js` sends `PUT /api/students/1006/marks`.
3. `Program.cs` reads the cookie: this is
   `teacher`, role `Teacher`.
4. `StudentsController.UpdateMarks` runs, because
   `[Authorize(Roles = "Teacher")]` says yes.
5. `StudentService.UpdateMarksAsync` checks that
   the subjects are correct for the group.
6. `MarksRepository.UpdateAsync` starts a
   transaction, writes one history row (31 to 40)
   and saves the new mark.
7. The service reads the student again, adds the
   total and returns it.
8. React shows the new result and the new line
   under "Changed marks".

**Do it yourself:** put a breakpoint (F9) on the
first line of each method in steps 4, 5 and 6. Press
F5 and change a mark. Use F10 and F11.

## Which feature is in which file

| Feature        | Backend            | React          |
| -------------- | ------------------ | -------------- |
| Result         | StudentService     | ResultPage     |
| Class list     | StudentRepository  | ClassListPage  |
| Add and edit   | StudentService     | StudentForm    |
| Dashboard      | DashboardRepository| DashboardPage  |
| Update marks   | MarksRepository    | MarksTable     |
| History        | MarksRepository    | MarksHistory   |
| CSV upload     | MarksImportService | UploadPage     |
| Login, lock    | AuthService        | LoginForm      |
| Password       | AuthService        | PasswordPage   |
| JWT            | TokenService       | not used       |
| Ask            | AssistantService   | AskPage        |
| Print, PDF     | not needed         | ResultPage     |
| Errors         | GlobalExceptionHandler | useAction  |
