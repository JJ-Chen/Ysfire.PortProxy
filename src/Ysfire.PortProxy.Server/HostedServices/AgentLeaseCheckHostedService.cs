using Microsoft.Extensions.Options;
using Serilog;
using Ysfire.PortProxy.Domains.Agents;
using Ysfire.PortProxy.Shared;

namespace Ysfire.PortProxy.HostedServices;

public sealed class AgentLeaseCheckHostedService(
    AgentManager agentManager,
    IOptions<AppSettings> options) : BackgroundService
{
    private static int _lastAgentCount;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var intervalSeconds = options.Value.CheckLeaseIntervalSeconds;
        if (intervalSeconds <= 0)
        {
            intervalSeconds = 60;
        }

        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(intervalSeconds));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                var agentCount = agentManager.ReleaseOutOfTimeRent();

                if (agentCount != _lastAgentCount)
                {
                    _lastAgentCount = agentCount;
                    Log.Information($"Agents count: {agentCount}");
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Agent lease check loop failed.");
            }
        }
    }
}