namespace Ysfire.PortProxy.Tcp;

public interface ITcpStrategy
{
    TcpResponse Execute(string jsonPram);
}