using Ysfire.PortProxy.Domains.Hosts;

namespace Ysfire.PortProxy.Repositories.Hosts;

public class HostJsonFileRepository : BaseJsonFileRepository<Host>, IHostRepository
{
    public HostJsonFileRepository() : base(nameof(Host))
    {
    }
}