using System.Data;
using Microsoft.Data.SqlClient;
using StudentMarks.Api.Models;

namespace StudentMarks.Api.Repositories;

public interface IDashboardRepository
{
    Task<Dashboard> GetAsync();
}

// Calls the stored procedure dbo.GetDashboard.
public class DashboardRepository
    : SqlRepository, IDashboardRepository
{
    public DashboardRepository(IConfiguration config)
        : base(config)
    {
    }

    public async Task<Dashboard> GetAsync()
    {
        await using var connection =
            CreateConnection();
        await using var command = new SqlCommand(
            "dbo.GetDashboard", connection);

        command.CommandType =
            CommandType.StoredProcedure;

        await connection.OpenAsync();

        await using var reader =
            await command.ExecuteReaderAsync();

        var dashboard = new Dashboard();

        // Result 1: the whole class
        if (await reader.ReadAsync())
        {
            dashboard.StudentCount =
                GetInt(reader, "StudentCount");
            dashboard.PassedCount =
                GetInt(reader, "PassedCount");
            dashboard.AverageTotal =
                GetDecimal(reader, "AverageTotal");
            dashboard.AverageAttendance = GetDecimal(
                reader, "AverageAttendance");
        }

        // Result 2: each group
        await reader.NextResultAsync();

        while (await reader.ReadAsync())
        {
            var group = new GroupSummary();

            group.StudyGroup =
                GetText(reader, "StudyGroup");
            group.StudentCount =
                GetInt(reader, "StudentCount");
            group.PassedCount =
                GetInt(reader, "PassedCount");
            group.AverageTotal =
                GetDecimal(reader, "AverageTotal");

            dashboard.Groups.Add(group);
        }

        // Result 3: first 5 ranks
        await reader.NextResultAsync();

        while (await reader.ReadAsync())
        {
            var topper = new Topper();

            // RANK() gives a bigger number type
            // (bigint) in SQL Server.
            topper.Position = (int)reader.GetInt64(
                reader.GetOrdinal("Position"));
            topper.RollNumber =
                GetInt(reader, "RollNumber");
            topper.Name = GetText(reader, "Name");
            topper.StudyGroup =
                GetText(reader, "StudyGroup");
            topper.Total = GetInt(reader, "Total");

            dashboard.Toppers.Add(topper);
        }

        return dashboard;
    }
}
