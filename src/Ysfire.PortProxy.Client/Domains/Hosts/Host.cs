using System.Text.Json.Serialization;
using Ysfire.PortProxy.ExternalCommand;
using Ysfire.PortProxy.Shared;

namespace Ysfire.PortProxy.Domains.Hosts;

public class Host
{
    public int Id { get; set; }
    public string IpAddress { get; set; }
    public int Port { get; set; }
    public string Alias { get; set; }
    public HostType HostType { get; set; }
    public bool Executable { get; set; }
    public string Pattern { get; set; }

    [JsonIgnore]
    public string ImageSource => HostType switch
    {
        HostType.SSH => "/images/linux.png",
        HostType.RDP => "/images/windows.png",
        HostType.API => "/images/swagger.png",
        _ => "/images/computer.png"
    };

    public Host()
    {
    }

    public Host(
        string ipAddress,
        int id = 0,
        string port = "22",
        string alias = "",
        HostType hostType = HostType.SSH,
        bool executable = false,
        string pattern = "")
    {
        Id = id;
        IpAddress = ipAddress;
        SetPort(port);
        Alias = alias;
        HostType = hostType;
        SetParrern(pattern);
        SetExecutable(executable);
    }

    public override string ToString() => $"[{Alias}]({HostType})-{IpAddress}:{Port}";

    public string GetCommand(string serverHost, string rentPort)
    {
        return Pattern.Replace("{host}", serverHost)
                      .Replace("{port}", rentPort);
    }

    public void Connect(string serverHost, string rentPort)
    {
        string command = GetCommand(serverHost, rentPort);

        if (Executable)
        {
            Task.Run(() =>
            {
                CMD.Execute(command);
            });
        }
    }

    private void SetParrern(string pattern = "")
    {
        if (!string.IsNullOrWhiteSpace(Pattern)) return;

        Pattern = !string.IsNullOrWhiteSpace(pattern)
            ? pattern
            : (HostType switch
            {
                HostType.SSH => "SSH root@{host} -p {port}",
                HostType.RDP => @"mstsc /v:{host}:{port}",
                HostType.API => @"start msedge http://{host}:{port}/swagger",
                _ => "{port}",
            });
    }

    private Host SetPort(string port)
    {
        if (!port.IsPort()) throw new ArgumentException("端口不合法。");
        Port = int.Parse(port);
        return this;
    }

    private Host SetExecutable(bool executable)
    {
        if (executable && string.IsNullOrWhiteSpace(Pattern)) throw new ArgumentException("已设置命令可执行，命令格式不可为空。");
        Executable = executable;
        return this;
    }
}