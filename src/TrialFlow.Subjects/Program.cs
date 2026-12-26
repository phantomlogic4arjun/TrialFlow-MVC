using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NServiceBus;
using NServiceBus.Transport.SqlServer;
using TrialFlow.Application.Subjects;
using TrialFlow.Application.Subjects.Commands;
using TrialFlow.Infrastructure.Subjects;

var runInstallers = args.Contains("--installers", StringComparer.OrdinalIgnoreCase);
var hostArguments = args.Where(argument =>
    !argument.Equals("--installers", StringComparison.OrdinalIgnoreCase)).ToArray();
var builder = Host.CreateApplicationBuilder(hostArguments);

var sqlConnectionString = builder.Configuration.GetConnectionString("TrialFlowSqlServer");
if (string.IsNullOrWhiteSpace(sqlConnectionString))
{
    throw new InvalidOperationException(
        "ConnectionStrings:TrialFlowSqlServer must be configured for the subject endpoint.");
}

if (runInstallers)
{
    await SubjectDatabaseInitializer.InitializeAsync(sqlConnectionString);
}

builder.Services.AddSingleton<ISubjectRepository>(
    _ => new SqlSubjectRepository(sqlConnectionString));

var endpointConfiguration = new EndpointConfiguration(CreateSubjectCommand.EndpointName);
endpointConfiguration.UseTransport(new SqlServerTransport(sqlConnectionString));
endpointConfiguration.UseSerialization<SystemJsonSerializer>();
builder.Services.AddNServiceBusEndpoint(endpointConfiguration);

if (runInstallers)
{
    builder.Services.AddNServiceBusInstallers();
}

await builder.Build().RunAsync();
