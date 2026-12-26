
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace TrialFlow.Enrollment.Data;

public class EnrollmentContextFactory
    : IDesignTimeDbContextFactory<EnrollmentContext>
{
    public EnrollmentContext CreateDbContext(string[] args)
    {
        var environment =
            Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT")
            ?? Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
            ?? "Development";

        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile(
                $"appsettings.{environment}.json",
                optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString =
            configuration.GetConnectionString("TrialFlowSqlServer");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "ConnectionStrings:TrialFlowSqlServer is not configured.");
        }

        var options =
            new DbContextOptionsBuilder<EnrollmentContext>();

        options.UseSqlServer(connectionString);

        return new EnrollmentContext(options.Options);
    }
}
