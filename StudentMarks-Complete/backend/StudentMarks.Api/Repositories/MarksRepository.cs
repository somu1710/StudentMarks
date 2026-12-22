using Microsoft.Data.SqlClient;
using StudentMarks.Api.Models;

namespace StudentMarks.Api.Repositories;

// Changes marks and keeps the history.
public class MarksRepository
    : SqlRepository, IMarksRepository
{
    private readonly TimeProvider _clock;

    public MarksRepository(
        IConfiguration config,
        TimeProvider clock)
        : base(config)
    {
        _clock = clock;
    }

    public async Task UpdateAsync(
        List<MarksRow> rows,
        string changedBy)
    {
        await using var connection =
            CreateConnection();
        await connection.OpenAsync();

        // One transaction for all rows. If row 7
        // fails, rows 1 to 6 are also removed.
        await using var transaction =
            connection.BeginTransaction();

        for (int i = 0; i < rows.Count; i++)
        {
            await SaveRowAsync(
                connection,
                transaction,
                rows[i],
                changedBy);
        }

        await transaction.CommitAsync();
    }

    public async Task<List<MarkChange>>
        GetHistoryAsync(int rollNumber)
    {
        const string sql = @"
            SELECT Subject, OldMark, NewMark,
                   ChangedBy, ChangedAt
            FROM dbo.MarksHistory
            WHERE RollNumber = @RollNumber
            ORDER BY HistoryId DESC";

        await using var connection =
            CreateConnection();
        await using var command =
            new SqlCommand(sql, connection);

        AddInt(command, "@RollNumber", rollNumber);

        await connection.OpenAsync();

        await using var reader =
            await command.ExecuteReaderAsync();

        var changes = new List<MarkChange>();

        while (await reader.ReadAsync())
        {
            var change = new MarkChange();

            change.Subject =
                GetText(reader, "Subject");
            change.OldMark =
                GetInt(reader, "OldMark");
            change.NewMark =
                GetInt(reader, "NewMark");
            change.ChangedBy =
                GetText(reader, "ChangedBy");
            change.ChangedAt =
                GetUtcTime(reader, "ChangedAt");

            changes.Add(change);
        }

        return changes;
    }

    public async Task<List<SubjectMatch>> FindAsync(
        string subject,
        int minimum,
        int maximum)
    {
        // Take the column name from our own list.
        // Any other text is refused.
        string? column = null;

        for (int i = 0;
             i < SubjectRules.Names.Length;
             i++)
        {
            if (SubjectRules.Names[i] == subject)
            {
                column = SubjectRules.Names[i];
            }
        }

        if (column == null)
        {
            throw new ArgumentException(
                "Unknown subject: " + subject);
        }

        string sql =
            "SELECT RollNumber, Name, "
            + column + " AS Mark "
            + "FROM dbo.Students "
            + "WHERE " + column
            + " BETWEEN @Minimum AND @Maximum "
            + "ORDER BY " + column
            + " DESC, RollNumber";

        await using var connection =
            CreateConnection();
        await using var command =
            new SqlCommand(sql, connection);

        AddInt(command, "@Minimum", minimum);
        AddInt(command, "@Maximum", maximum);

        await connection.OpenAsync();

        await using var reader =
            await command.ExecuteReaderAsync();

        var matches = new List<SubjectMatch>();

        while (await reader.ReadAsync())
        {
            var match = new SubjectMatch();

            match.RollNumber =
                GetInt(reader, "RollNumber");
            match.Name = GetText(reader, "Name");
            match.Mark = GetInt(reader, "Mark");

            matches.Add(match);
        }

        return matches;
    }

    // 1. Read the old marks
    // 2. Write one history row for each change
    // 3. Save the new marks
    private async Task SaveRowAsync(
        SqlConnection connection,
        SqlTransaction transaction,
        MarksRow row,
        string changedBy)
    {
        int?[] oldMarks = await ReadMarksAsync(
            connection, transaction, row.RollNumber);

        int?[] newMarks =
            SubjectRules.ToArray(row.Marks);

        for (int i = 0; i < newMarks.Length; i++)
        {
            bool bothHaveValue =
                oldMarks[i] != null
                && newMarks[i] != null;

            if (bothHaveValue
                && oldMarks[i] != newMarks[i])
            {
                await AddHistoryAsync(
                    connection,
                    transaction,
                    row.RollNumber,
                    SubjectRules.Names[i],
                    oldMarks[i],
                    newMarks[i],
                    changedBy);
            }
        }

        const string sql = @"
            UPDATE dbo.Students
            SET Tamil = @Tamil,
                English = @English,
                Maths = @Maths,
                Physics = @Physics,
                Chemistry = @Chemistry,
                ComputerScience = @ComputerScience,
                Biology = @Biology
            WHERE RollNumber = @RollNumber";

        await using var command = new SqlCommand(
            sql, connection, transaction);

        for (int i = 0; i < newMarks.Length; i++)
        {
            AddInt(command,
                "@" + SubjectRules.Names[i],
                newMarks[i]);
        }

        AddInt(command,
            "@RollNumber", row.RollNumber);

        await command.ExecuteNonQueryAsync();
    }

    private static async Task<int?[]> ReadMarksAsync(
        SqlConnection connection,
        SqlTransaction transaction,
        int rollNumber)
    {
        // UPDLOCK: another teacher must wait until
        // we finish. So the old mark in the
        // history is always correct.
        const string sql = @"
            SELECT Tamil, English, Maths,
                   Physics, Chemistry,
                   ComputerScience, Biology
            FROM dbo.Students WITH (UPDLOCK)
            WHERE RollNumber = @RollNumber";

        await using var command = new SqlCommand(
            sql, connection, transaction);

        AddInt(command, "@RollNumber", rollNumber);

        await using var reader =
            await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
        {
            throw new InvalidOperationException(
                "Student " + rollNumber
                + " was deleted.");
        }

        var marks =
            new int?[SubjectRules.Names.Length];

        for (int i = 0; i < marks.Length; i++)
        {
            marks[i] = GetIntOrNull(
                reader, SubjectRules.Names[i]);
        }

        return marks;
    }

    private async Task AddHistoryAsync(
        SqlConnection connection,
        SqlTransaction transaction,
        int rollNumber,
        string subject,
        int? oldMark,
        int? newMark,
        string changedBy)
    {
        const string sql = @"
            INSERT INTO dbo.MarksHistory
            (
                RollNumber, Subject,
                OldMark, NewMark,
                ChangedBy, ChangedAt
            )
            VALUES
            (
                @RollNumber, @Subject,
                @OldMark, @NewMark,
                @ChangedBy, @ChangedAt
            )";

        await using var command = new SqlCommand(
            sql, connection, transaction);

        AddInt(command, "@RollNumber", rollNumber);
        AddText(command, "@Subject", subject);
        AddInt(command, "@OldMark", oldMark);
        AddInt(command, "@NewMark", newMark);
        AddText(command, "@ChangedBy", changedBy);
        AddTime(command, "@ChangedAt",
            _clock.GetUtcNow().UtcDateTime);

        await command.ExecuteNonQueryAsync();
    }
}
