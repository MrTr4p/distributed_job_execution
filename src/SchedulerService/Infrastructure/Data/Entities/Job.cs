using SchedulerService.Domain.Enums;
using SchedulerService.Infrastructure.Data.Common;

namespace SchedulerService.Infrastructure.Data.Entities;


public class Job : BaseEntity, IAuditable
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Command { get; set; } = string.Empty;
    public int TimeoutSeconds { get; set; } = 300;
    public int MaxRetries { get; set; } = 3;
    public JobStatus JobStatus { get; set; }
    public JobType JobType { get; set; }
    public int? Retries { get; set; }
    public Guid AgentId { get; set; }
    public Agent? Agent { get; set; }
    public ICollection<JobLog>? JobLog { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; }
}