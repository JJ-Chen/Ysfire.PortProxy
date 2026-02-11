using Ysfire.PortProxy.Domains.Agents;

namespace Ysfire.PortProxy.Repositories.Agents;

public class AgentJsonFileRepository : BaseJsonFileRepository<Agent>, IAgentRepository
{
    public AgentJsonFileRepository() : base(nameof(Agent))
    {
    }

    public Agent? Get(string connectAddress, int connectPort)
    {
        return Instance.FirstOrDefault(agent => agent.ConnectAddress == connectAddress && agent.ConnectPort == connectPort);
    }
}