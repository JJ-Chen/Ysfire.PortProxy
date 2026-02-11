using System.Net;
using Ysfire.PortProxy.Shared;

namespace Ysfire.PortProxy.Domains.Agents;

public class Agent
{
    #region Constructors

    internal Agent(int listenPort, int connectPort, string connectAddress)
    {
        ListenPort = listenPort;
        ListenAddress = GetInterNetworkAddress();
        ConnectPort = connectPort;
        ConnectAddress = connectAddress;
        LastActiveTime = UnixTime.Milliseconds(DateTime.Now);

        ExternalCommand.Netsh.Interface.PortProxy.AddV4tov4(ListenPort, ConnectAddress, ConnectPort, ListenAddress);
    }

    protected Agent()
    {
    }

    #endregion Constructors

    #region Properties

    public int ListenPort { get; set; }
    public string ListenAddress { get; set; }
    public int ConnectPort { get; set; }
    public string ConnectAddress { get; set; }
    public long LastActiveTime { get; set; }
    public string LastActiveTimeStr => UnixTime.ToDateTime(LastActiveTime).ToString();

    #endregion Properties

    #region Methods

    internal Agent UpdateLastActiveTime()
    {
        LastActiveTime = UnixTime.Milliseconds(DateTime.Now);
        return this;
    }

    internal void Release()
    {
        ExternalCommand.Netsh.Interface.PortProxy.DeleteV4tov4(ListenPort, ListenAddress);
    }

    /// <summary>
    /// 获取服务器外网 IP
    /// </summary>
    /// <returns></returns>
    private string GetInterNetworkAddress()
    {
        string hostName = Dns.GetHostName();
        IPAddress[] addresses = Dns.GetHostAddresses(hostName);
        return addresses.FirstOrDefault(ipAddress => ipAddress.AddressFamily.ToString() == "InterNetwork").ToString();
    }

    #endregion Methods
}