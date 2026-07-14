using Hangfire;

namespace Scheduler.API.Services;

public class MaintenanceService
{
    [AutomaticRetry(Attempts = 3)] // Enterprise-level resilience
    public void CleanupOldInvoices()
    {
        Console.WriteLine($"[{DateTime.Now}] Starting invoice cleanup...");
        // Simulation of a long-running DB task
        Thread.Sleep(2000);
        Console.WriteLine($"[{DateTime.Now}] Cleanup completed successfully.");
    }

    public void GenerateQuarterlyReport(string reportId)
    {
        Console.WriteLine($"[{DateTime.Now}] Generating report {reportId}...");
        Thread.Sleep(5000);
        Console.WriteLine($"[{DateTime.Now}] Report {reportId} is ready.");
    }
}
