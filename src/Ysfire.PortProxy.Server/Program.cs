using Microsoft.Extensions.DependencyInjection.Extensions;
using Serilog;
using Serilog.Events;
using Ysfire.PortProxy.Domains.Agents;
using Ysfire.PortProxy.Domains.Users;
using Ysfire.PortProxy.HostedServices;
using Ysfire.PortProxy.Repositories.Agents;
using Ysfire.PortProxy.Repositories.Users;
using Ysfire.PortProxy.Shared;
using Ysfire.PortProxy.Tcp;
using Ysfire.PortProxy.Tcp.Strategies;

ConfigLogger();

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSerilog();
builder.Services.AddWindowsService();

builder.Services.Configure<AppSettings>(builder.Configuration);

builder.Services.TryAddSingleton<TcpRequestStrategyFactory>();

builder.Services.TryAddTransient<RentStrategy>();
builder.Services.TryAddTransient<ChangePasswordStrategy>();

builder.Services.TryAddTransient<AgentManager>();
builder.Services.TryAddTransient<UserManager>();

builder.Services.TryAddTransient<IAgentRepository, AgentJsonFileRepository>();
builder.Services.TryAddTransient<IUserRepository, UserJsonFileRepository>();

builder.Services.AddHostedService<TcpServerService>();
builder.Services.AddHostedService<AgentLeaseCheckHostedService>();

try
{
    Log.Information("Starting host.");

    var host = builder.Build();
    host.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Host terminated unexpectedly!");
    Environment.ExitCode = 1;
}
finally
{
    Log.CloseAndFlush();
}

static void ConfigLogger()
{
    Log.Logger = new LoggerConfiguration()
        .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
        .Enrich.FromLogContext()
        .WriteTo.Async(c => c.File(
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs", "App.log"),
            rollingInterval: RollingInterval.Day,
            fileSizeLimitBytes: 52_428_800, // 50M
            rollOnFileSizeLimit: true,
            retainedFileCountLimit: 2)
        )
        .WriteTo.Async(c => c.Console())
        .CreateLogger();
}