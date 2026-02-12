using SchedulerService.Domain.Enums;
using SchedulerService.Infrastructure.Data.Common;

namespace SchedulerService.Infrastructure.Data.Entities;


public class JobSchedule: BaseEntity
{

    public ScheduleType JobScheduleType {get;set;} = ScheduleType.OneTime;

    public string? CronValue {get;set;} 

    public Guid JobId {get;set;}

    public Job? Job {get;set;}
}