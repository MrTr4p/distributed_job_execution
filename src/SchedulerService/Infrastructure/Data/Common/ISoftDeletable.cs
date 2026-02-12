namespace SchedulerService.Infrastructure.Data.Common;

public interface ISoftDeletable
{
    public DateTime DeletedAt {get;set;}
    
}