using Ysfire.PortProxy.Repositories;

namespace Ysfire.PortProxy.Domains.Agents;

public interface IAgentRepository : IBaseRepository<Agent>
{
    Agent? Get(string connectAddress, int connectPort);
}