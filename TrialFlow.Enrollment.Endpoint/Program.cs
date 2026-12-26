

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NServiceBus.Persistence.Sql;
using TrialFlow.Enrollment.Data;

var builder = Host.CreateApplicationBuilder(args);

builder.Configuration.AddUserSecrets<Program>(
    optional: true);

var sqlConnectionString =
    builder.Configuration.GetConnectionString("TrialFlowSqlServer");

if (string.IsNullOrWhiteSpace(sqlConnectionString))
{
    throw new InvalidOperationException(
        "ConnectionStrings:TrialFlowSqlServer is not configured.");
}

var endpointConfiguration =
    new EndpointConfiguration("TrialFlow.Enrollment.Endpoint");

var transport = new SqlServerTransport(sqlConnectionString)
{
    TransportTransactionMode = TransportTransactionMode.ReceiveOnly
};

endpointConfiguration.UseTransport(transport);

endpointConfiguration.UseSerialization<SystemJsonSerializer>();
endpointConfiguration.EnableInstallers();

// SQL Persistence: stores Outbox data in TrialFlow2026.
var persistence =
    endpointConfiguration.UsePersistence<SqlPersistence>();

persistence.SqlDialect<SqlDialect.MsSqlServer>();

persistence.ConnectionBuilder(
    () => new SqlConnection(sqlConnectionString));

// Coordinate business data and outgoing messages.
endpointConfiguration.EnableOutbox();

builder.Services.AddNServiceBusEndpoint(endpointConfiguration);

// Share NServiceBus's database connection and transaction with EF Core.
builder.Services.AddScoped(provider =>
{
    var session = provider.GetRequiredService<ISqlStorageSession>();

    var context = new EnrollmentContext(
        new DbContextOptionsBuilder<EnrollmentContext>()
            .UseSqlServer(session.Connection)
            .Options);

    context.Database.UseTransaction(session.Transaction);

    session.OnSaveChanges(
        (_, cancellationToken) =>
            context.SaveChangesAsync(cancellationToken));

    return context;
});

await builder.Build().RunAsync();
