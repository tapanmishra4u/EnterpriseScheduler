using Hangfire;

using Microsoft.AspNetCore.Mvc;

using Scheduler.API.Services;

namespace Scheduler.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobsController : ControllerBase
{
    private readonly IBackgroundJobClient _backgroundJobs;
    private readonly IRecurringJobManager _recurringJobs;

    public JobsController(IBackgroundJobClient backgroundJobs, IRecurringJobManager recurringJobs)
    {
        _backgroundJobs = backgroundJobs;
        _recurringJobs = recurringJobs;
    }

    [HttpPost("fire-and-forget")]
    public IActionResult CreateReport(string reportId)
    {
        // One-time background job
        _backgroundJobs.Enqueue<MaintenanceService>(service => service.GenerateQuarterlyReport(reportId));
        return Ok(new { message = $"Job for report {reportId} enqueued." });
    }

    [HttpPost("schedule-recurring")]
    public IActionResult ScheduleCleanup()
    {
        // Recurring job (e.g., every day at midnight)
        _recurringJobs.AddOrUpdate<MaintenanceService>(
            "invoice-cleanup",
            service => service.CleanupOldInvoices(),
            Cron.Daily);

        return Ok(new { message = "Recurring cleanup job scheduled." });
    }
}
