using Ysfire.PortProxy.Shared;

namespace Ysfire.PortProxy.Domains.Settings;

public class Setting
{
    public string IpAddress { get; set; }
    public int Port { get; set; }
    public string UserName { get; set; }
    public string PassWord { get; set; }
    public bool IsSavePassword { get; set; }

    public Setting()
    {
    }

    public Setting(string ipAddress, string port, string userName, string passwrod, bool isSavePassword = false)
    {
        SetIpAddress(ipAddress);
        SetPort(port);
        UserName = userName;
        PassWord = passwrod;
        IsSavePassword = isSavePassword;
    }

    private Setting SetIpAddress(string ipAddress)
    {
        if (!ipAddress.IsIPAddress()) throw new ArgumentException("服务器 IP 地址不合法，请重新填写。");
        IpAddress = ipAddress;
        return this;
    }

    private Setting SetPort(string port)
    {
        if (!port.IsPort()) throw new ArgumentException("端口不合法，请重新填写。");
        Port = int.Parse(port);
        return this;
    }
}