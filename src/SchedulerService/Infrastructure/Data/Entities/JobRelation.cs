using SchedulerService.Domain.Enums;
using SchedulerService.Infrastructure.Data.Common;

namespace SchedulerService.Infrastructure.Data.Entities;


public class JobRelation
{

    public Guid ParentId {get;set;}

    public Job? Parent {get;set;}

    public Guid ChildId {get;set;}

    public Job? Child {get;set;}

    public RelationType RelationType {get;set;} = RelationType.OnSuccess;
}