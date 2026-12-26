var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var sqlConnectionString = builder.Configuration.GetConnectionString("TrialFlowSqlServer");
if (string.IsNullOrWhiteSpace(sqlConnectionString))
{
    throw new InvalidOperationException(
        "ConnectionStrings:TrialFlowSqlServer must be configured to send subject commands.");
}

var endpointConfiguration = new EndpointConfiguration("TrialFlow.Web");
endpointConfiguration.SendOnly();
endpointConfiguration.UseTransport(new SqlServerTransport(sqlConnectionString));
endpointConfiguration.UseSerialization<SystemJsonSerializer>();
builder.Services.AddNServiceBusEndpoint(endpointConfiguration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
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


app.Run();
