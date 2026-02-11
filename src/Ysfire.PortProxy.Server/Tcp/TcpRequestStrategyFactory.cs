using Ysfire.PortProxy.Tcp.Strategies;

namespace Ysfire.PortProxy.Tcp;

public class TcpRequestStrategyFactory(IServiceProvider serviceProvider)
{
    public ITcpStrategy? Create(RequestMethod method) => method switch
    {
        RequestMethod.Rent => GetRequiredService<RentStrategy>(),
        RequestMethod.ChangePassword => GetRequiredService<ChangePasswordStrategy>(),
        _ => null,
    };

    private T GetRequiredService<T>() => serviceProvider.GetRequiredService<T>();
}