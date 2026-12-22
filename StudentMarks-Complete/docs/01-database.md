# 1. Database

File: `database/Setup.sql`

One script creates everything. You can run it again
and again. This is called **idempotent**: the second
run changes nothing.

How it does this:

```sql
IF OBJECT_ID('dbo.Students') IS NULL
CREATE TABLE dbo.Students ( ... );
```

"Create the table only when it does not exist."

## Tables

```
Students (RollNumber)
   |  1 student has 1 login
   |--- Users (RollNumber)
   |  1 student has many changes
   |--- MarksHistory (RollNumber)
```

### Students

- **What:** one row for each student, with details
  and marks.
- **Why these columns:** `StudyGroup` decides if the
  student has `ComputerScience` or `Biology`. The
  other one is NULL.
- **How it is protected:** CHECK constraints.

```sql
CHECK (StudyGroup = 'Maths Biology'
   AND Biology IS NOT NULL
   AND ComputerScience IS NULL ...)
```

**Why check again when C# already checks?** Someone
can change data directly in SSMS. The database is the
last guard.

**Why is Total not a column?** It can be calculated.
If we store it, it can become wrong when a mark
changes. Store facts, calculate the rest.

### Users

- **What:** one row for each login.
- **Why separate from Students:** a teacher has a
  login but is not a student. Marks and passwords
  have different jobs.
- **Important columns:**
  - `PasswordHash`: never the real password
  - `Role`: Teacher or Student
  - `RollNumber`: foreign key, NULL for a teacher
  - `FailedCount`, `LockedUntil`: account lock

### MarksHistory

- **What:** who changed which mark, when, from what,
  to what.
- **Why:** when a mark is questioned, you can answer.
  This is called an **audit trail**.
- **How:** `MarksRepository` writes it in the same
  transaction as the new mark.
- **Index** on `RollNumber`: we always search by it.
  Without an index, SQL Server reads the whole table.
  Like finding a word in a book without the index
  pages.

## View: StudentResults

- **What:** a saved SELECT that you use like a table.
- **Why:** the class list and the dashboard both need
  the total and pass or fail. We write it once.
- **How:**

```sql
COALESCE(ComputerScience, Biology)
```

COALESCE gives the first value that is not NULL. So
it works for both groups.

**Note:** the pass mark 35 is in two places: here and
in `SubjectRules.cs`. Change both together.

## Stored procedure: GetDashboard

- **What:** SQL code saved in the database, with a
  name.
- **Why:** the dashboard needs three results. One
  call brings all three.
- **How:** three SELECT statements.
  1. `COUNT`, `SUM`, `AVG` for the whole class
  2. The same with `GROUP BY StudyGroup`
  3. First 5 ranks with `RANK()`

```sql
RANK() OVER (ORDER BY Total DESC)
```

| Function     | Totals 581, 571, 571, 560 |
| ------------ | ------------------------- |
| ROW_NUMBER() | 1, 2, 3, 4                |
| RANK()       | 1, 2, 2, 4                |
| DENSE_RANK() | 1, 2, 2, 3                |

We use RANK, because two students with the same total
must have the same rank.

`WITH Ranked AS (...)` is a **CTE**: a named result
for one query. We need it because WHERE cannot use
RANK() directly.

## Upgrading an old table

Section 2 of the script changes the first version of
the table. Two things to learn:

- A column used in a CHECK cannot be changed. So the
  script drops the CHECK, changes the column, and
  adds the CHECK again.
- `ADD ... NOT NULL` needs a value for old rows. So
  it uses a DEFAULT, then removes it.

In companies this is called a **database migration**.

## Interview questions

1. What is the difference between a view and a table?
2. Primary key and foreign key: what does each do?
3. RANK, DENSE_RANK and ROW_NUMBER: what is the
   difference?
4. Why do we need an index? What is its cost?
   (Each INSERT and UPDATE must also change it.)
5. When do you use a stored procedure?

## Try it

```sql
EXEC dbo.GetDashboard;

SELECT * FROM dbo.StudentResults
WHERE Passed = 0;

SELECT * FROM dbo.MarksHistory;
```
