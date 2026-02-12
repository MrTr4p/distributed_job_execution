using SchedulerService.Domain.Enums;
using SchedulerService.Infrastructure.Data.Common;

namespace SchedulerService.Infrastructure.Data.Entities;

public class Agent : BaseEntity, IAuditable
{

    public JobType JobType { get; set; }
    public AgentStatus AgentStatus { get; set; } = AgentStatus.Offline;
    public string Name { get; set; } = string.Empty;
    public string ConnectionString { get; set; } = string.Empty;
    public DateTime LastHeartbeat { get; set; }
    public int Capacity { get; set; } = 1;
    public int CurrentLoad { get; set; } = 0;
    public ICollection<Job>? Jobs { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; }
}

