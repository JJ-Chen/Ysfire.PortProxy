using Serilog;
using System.Text.Json;
using Ysfire.PortProxy.Domains.Agents;
using Ysfire.PortProxy.DTO.Agents;

namespace Ysfire.PortProxy.Tcp.Strategies;

public class RentStrategy(AgentManager agentManager) : ITcpStrategy
{
    public TcpResponse Execute(string jsonPram)
    {
        var rentAgentDto = JsonSerializer.Deserialize<RentAgentDto>(jsonPram);
        var agent = agentManager.Rent(rentAgentDto.ConnectAddress, rentAgentDto.ConnectPort);
        var port = agent.ListenPort.ToString();
        Log.Information($"Rent: {port}, LastActiveTime update to: {agent.LastActiveTimeStr}");
        return new TcpResponse(true, port, string.Empty);
    }
}