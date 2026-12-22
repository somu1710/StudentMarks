# 3. Repositories

Folder: `backend/StudentMarks.Api/Repositories`

A repository is the only place that has SQL. The
service says "give me student 1001". It does not know
how.

**Why an interface for each repository?** (for example
`IStudentRepository`)

- The service depends on the interface, not on SQL
  Server. This is the **D** in SOLID: Dependency
  Inversion.
- In a unit test we give a fake repository. No
  database is needed. See `Fakes.cs`.

We use **ADO.NET**: you write the SQL yourself. Entity
Framework Core writes most SQL for you. Learn ADO.NET
first, then you understand what EF Core does.

## The pattern in every method

```csharp
// 1. Open a connection
await using var connection =
    CreateConnection();
await connection.OpenAsync();

// 2. Prepare the command
await using var command =
    new SqlCommand(sql, connection);
AddInt(command, "@RollNumber", rollNumber);

// 3. Run it
await using var reader =
    await command.ExecuteReaderAsync();
```

| Method               | Use it for             |
| -------------------- | ---------------------- |
| ExecuteReaderAsync   | SELECT with rows       |
| ExecuteScalarAsync   | One value, like COUNT  |
| ExecuteNonQueryAsync | INSERT, UPDATE, DELETE |

`await using` closes the connection at the end, also
when an error happens.

`async` and `await`: while SQL Server works, the
thread is free for other users.

## SqlRepository

- **What:** the parent class of all repositories.
- **Why:** connection string and helper methods are
  the same everywhere. Write once.
- **How:** it is `abstract`, so you cannot create it
  directly. The methods are `protected`, so only child
  classes can use them.
- `Add` changes C# `null` to `DBNull.Value`. SQL
  Server needs this.
- `GetUtcTime` marks the time as UTC. If not, the
  browser shows the wrong time.

**SQL injection:** values always go as parameters.

```csharp
// WRONG: the user can type SQL code
"WHERE Name = '" + name + "'"

// RIGHT: the value is never read as SQL
"WHERE Name = @Name"
```

## StudentRepository

Reads and writes `dbo.Students`.

**GetAsync** - one student, or null.

**SearchAsync** - the class list.

- Optional filter: an empty value matches everyone.

```sql
WHERE (@Group = ''
       OR StudyGroup = @Group)
```

- Paging: skip some rows, take the next ones.

```sql
OFFSET @Skip ROWS
FETCH NEXT @Take ROWS ONLY
```

  `Skip = (page - 1) * pageSize`

- Sorting: a column name **cannot** be a parameter.
  So an `if` chooses it from fixed text. The text from
  the user never goes into the SQL.
- `LIKE`: if the user types `%`, it must mean a normal
  `%`. So `AddFilters` puts `\` before it.

**AddAsync** - a new student **and** a new login.

- Uses a **transaction**: both are saved, or nothing.
- Without it, a student could exist with no login.
- Real world: money leaves account A and arrives in
  account B. Both, or nothing.
- If the roll number exists, SQL Server gives error
  2627. `catch ... when` catches only this error and
  returns `false`. All other errors go on.

**Why not check first with a SELECT?** Two teachers
can add 1050 at the same moment. Both checks say "not
there", then one INSERT fails anyway. The primary key
is the only safe check.

**UpdateDetailsAsync** - `rows == 1` tells if the roll
number exists.

**DeleteAsync** - history first, then login, then
student. The foreign keys need this order.

## MarksRepository

Changes marks and writes the history.

**UpdateAsync** - takes a list. One student from the
page is a list with one row. A CSV file is a list with
many rows. The same code works for both. All rows are
in one transaction.

**SaveRowAsync**
1. Read the old marks.
2. For each changed mark, add a history row.
3. Save the new marks.

`WITH (UPDLOCK)`: two teachers change the same student
at the same time. The second one waits. So "old mark"
is always correct.

**GetHistoryAsync** - newest change first.

**FindAsync** - students with a mark between two
values in one subject. The column name must be in
`SubjectRules.Names`. If not, it throws an error. This
is a **whitelist**.

`TimeProvider` is used instead of `DateTime.UtcNow`.
See 11-tests.md.

## DashboardRepository

Calls the stored procedure.

- `CommandType.StoredProcedure`: the text is a name,
  not SQL.
- `NextResultAsync` goes to the next result. The
  procedure has three.
- `RANK()` returns `bigint`, which is `long` in C#. So
  we read it with `GetInt64`. `GetInt32` gives an
  error.

## UserRepository

Reads and writes `dbo.Users`.

**GetAsync** - one user, or null.

**AddFailureAsync** - adds 1 to the wrong password
count. At 5 it sets the lock time.

```sql
FailedCount = FailedCount + 1
```

SQL adds the 1, not C#. If C# reads 3 and writes 4,
two wrong logins at the same time both write 4. One is
lost. This problem is called a **race condition**.

**ClearFailuresAsync** - after a good login.

**UpdatePasswordAsync** - saves the new hash.

## Interview questions

1. What is the repository pattern? Why use it?
2. How do you prevent SQL injection?
3. What is a transaction? What does ACID mean?
4. What does `using` do?
5. ExecuteReader, ExecuteScalar, ExecuteNonQuery: when
   do you use each?
6. ADO.NET or EF Core: what is good about each?
