using Hangfire;
using Hangfire.SqlServer;

using Microsoft.Data.SqlClient;

using Scheduler.API.Services;

var builder = WebApplication.CreateBuilder(args);

// 0. Database Pre-check (Author: Tapan Mishra)
var connectionString = builder.Configuration.GetConnectionString("HangfireConnection") ?? "Server=localhost;Database=HangfireDB;Trusted_Connection=True;TrustServerCertificate=True;";
using (var conn = new SqlConnection(connectionString.Replace("Database=HangfireDB", "Database=master")))
{
    conn.Open();
    using var cmd = new SqlCommand("IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'HangfireDB') CREATE DATABASE HangfireDB", conn);
    cmd.ExecuteNonQuery();
}

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// 1. Configure Hangfire with SQL Server
// Use the pre-checked connection string (Author: Tapan Mishra)
builder.Services.AddHangfire(configuration => configuration
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseSqlServerStorage(connectionString, new SqlServerStorageOptions
    {
        CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
        SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
        QueuePollInterval = TimeSpan.Zero,
        UseRecommendedIsolationLevel = true,
        DisableGlobalLocks = true // High performance setting
    }));

// 2. Add the processing server
builder.Services.AddHangfireServer();

builder.Services.AddTransient<MaintenanceService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();

// 3. Map Hangfire Dashboard (Enterprise UI)
app.UseHangfireDashboard();

app.MapControllers();

app.Run();
