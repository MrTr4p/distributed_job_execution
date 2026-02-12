using Microsoft.EntityFrameworkCore;
using SchedulerService.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddDbContext<JobPlatformDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("JobPlatformDb")));

builder.Services.AddControllers();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}



app.Run();

