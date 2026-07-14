# Project 14: Enterprise Job Scheduler (Hangfire)

## **Overview**
A robust, distributed job scheduling system designed to handle background processing, recurring maintenance tasks, and delayed workflows with high reliability.

## **Architectural Pillars**

### **1. Distributed Job Execution**
By using **Hangfire** backed by **SQL Server**, we ensure that jobs are persistent. If the server crashes or restarts, the jobs are not lost; they are picked up by the next available worker.
- **Automatic Retries**: Critical jobs are decorated with `[AutomaticRetry]`, ensuring that temporary failures (like a database timeout) don't kill the entire workflow.
- **Dashboard Visibility**: Includes the **Hangfire Dashboard**, providing real-time monitoring of successful, failed, and enqueued jobs.

### **2. Scalability & Locks**
- **Distributed Locks**: Hangfire ensures that a specific recurring job (like `CleanupOldInvoices`) is never executed by two workers at the exact same time, preventing data corruption.
- **Redis Integration**: For high-scale enterprise scenarios, we recommend using the **Hangfire.Redis** storage provider, which offers lower latency and superior distributed locking performance compared to SQL Server.
- **Parallel Processing**: You can scale your processing power simply by adding more "Hangfire Servers" to your cluster.

### **3. Enterprise Scenarios**
- **Batch Processing**: Periodically aggregate sales data from millions of transactions into quarterly reports.
- **System Cleanup**: Automatically purge expired logs, temporary files, or inactive user data every night.
- **Email Bursting**: Queue thousands of welcome emails without slowing down the user registration API.

---
## **Key Components**
- `JobsController.cs`: The entry point for triggering background work.
- `MaintenanceService.cs`: Contains the actual business logic for background tasks.
- `/hangfire`: The URL to access the administrative monitoring dashboard.
