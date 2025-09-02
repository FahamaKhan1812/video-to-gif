using MediaJobs.Infrastructure;
using MediaJobs.Worker;
using MediaJobs.Worker.Interfaces;
using MediaJobs.Worker.Services;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();
builder.Services.AddInfrastructureLayer(builder.Configuration);
builder.Services.AddScoped<IVideoProcessingService, VideoProcessingService>();
var host = builder.Build();
host.Run();