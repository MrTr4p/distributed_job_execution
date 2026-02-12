using SchedulerService.Domain.Enums;
using SchedulerService.Infrastructure.Data.Common;

namespace SchedulerService.Infrastructure.Data.Entities;


public class JobLog: BaseEntity
{
    public string? ErrorMessage {get;set;}    
    public string[] Logs {get;set;} = [];
    public DateTime EndTime {get;set;}
    public DateTime StartTime {get;set;}
    public JobStatus JobStatus {get;set;}
    public Guid JobId {get;set;}
    public Job? Job {get;set;}
    public Guid AgentId {get;set;}
    public Agent? Agent {get;set;}
    public int RetryAttempt {get;set;}
}