using Microsoft.Extensions.Options;
using Serilog;
using System;
using System.Collections.Immutable;
using System.Linq;
using Ysfire.PortProxy.Shared;

namespace Ysfire.PortProxy.Domains.Agents;

public class AgentManager(IOptions<AppSettings> options, IAgentRepository repository)
{
    #region Fields

    private readonly AppSettings _appSettings = options.Value;

    #endregion Fields

    #region Public Methods

    /// <summary>
    /// 释放超时的端口代理
    /// </summary>
    /// <returns></returns>
    public int ReleaseOutOfTimeRent()
    {
        var agentList = repository.GetList();
        var outOfTimeRent = agentList?.Where(
            agent => (DateTime.Now - UnixTime.ToDateTime(agent.LastActiveTime)).TotalSeconds > _appSettings.LeaseInSecend);

        if (outOfTimeRent != null && outOfTimeRent.Any())
        {
            var outOfTimeRentAgents = outOfTimeRent.ToList();

            for (int i = 0; i < outOfTimeRentAgents.Count; i++)
            {
                Agent agent = agentList[i];
                agent.Release();
                repository.Remove(agent);

                Log.Information("Remove Agent: {@agent}", agent);
            }
        }

        return repository.GetList()?.Count ?? 0;
    }

    /// <summary>
    /// 出租端口代理
    /// </summary>
    /// <param name="connectAddress"></param>
    /// <param name="connectPort"></param>
    /// <returns></returns>
    public Agent Rent(string connectAddress, int connectPort)
    {
        var agent = Get(connectAddress, connectPort);

        // 未分配
        if (agent is null)
        {
            int listenPort = GetUnRentedPort();
            agent = new Agent(listenPort, connectPort, connectAddress);
            return repository.Add(agent);
        }
        // 已分配
        else
        {
            agent.UpdateLastActiveTime();
            repository.Update();
            return agent;
        }
    }

    /// <summary>
    /// 移除端口代理
    /// </summary>
    /// <param name="connectAddress"></param>
    /// <param name="connectPort"></param>
    public void Remove(string connectAddress, int connectPort)
    {
        var agent = Get(connectAddress, connectPort);
        agent.Release();
        repository.Remove(agent);
    }

    #endregion Public Methods

    #region Help Methods

    private Agent Get(string connectAddress, int connectPort)
    {
        return repository.Get(connectAddress, connectPort);
    }

    /// <summary>
    /// 随机获取未分端口
    /// </summary>
    /// <returns></returns>
    private int GetUnRentedPort()
    {
        var rentedPorts = repository.GetList().Select(a => a.ListenPort).Distinct().ToImmutableList();

        if (rentedPorts == null || rentedPorts.Count == 0)
            return GetRandomPortInRange();

        int result;
        while (rentedPorts.Contains(result = GetRandomPortInRange())) { }
        return result;
    }

    /// <summary>
    /// 随机生成定义范围内端口
    /// </summary>
    /// <returns></returns>
    private int GetRandomPortInRange() => Random.Shared.Next(_appSettings.MinPort, _appSettings.MaxPort);

    #endregion Help Methods
}