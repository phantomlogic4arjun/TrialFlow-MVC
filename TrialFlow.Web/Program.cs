
using NServiceBus;
using Microsoft.EntityFrameworkCore;
using TrialFlow.Enrollment.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddScoped<
    TrialFlow.Web.Composers.Screening.ScreeningComposer>();

// Read SQL Server connection string.
var connectionString =
    builder.Configuration.GetConnectionString("TrialFlowSqlServer");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "ConnectionStrings:TrialFlowSqlServer is not configured.");
}

builder.Services.AddDbContext<EnrollmentContext>(options =>
    options.UseSqlServer(connectionString));

// Configure Web as a send-only NServiceBus endpoint.
var endpointConfiguration =
    new EndpointConfiguration("TrialFlow.Web");

endpointConfiguration.SendOnly();

var transport = new SqlServerTransport(connectionString);

var routing = endpointConfiguration.UseTransport(transport);

routing.RouteToEndpoint(
    typeof(TrialFlow.Enrollment.Screening.Commands.ScreenSubject),
    "TrialFlow.Enrollment.Endpoint");

endpointConfiguration.UseSerialization<SystemJsonSerializer>();

// Let the .NET host manage NServiceBus lifecycle.
builder.Services.AddNServiceBusEndpoint(endpointConfiguration);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

await app.RunAsync();
