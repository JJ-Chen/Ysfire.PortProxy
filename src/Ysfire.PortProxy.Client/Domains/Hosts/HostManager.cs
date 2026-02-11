using System.IO;
using System.Text.Json;
using Ysfire.PortProxy.DTO.Agents;
using Ysfire.PortProxy.Shared;
using Ysfire.PortProxy.Tcp;

namespace Ysfire.PortProxy.Domains.Hosts;

public class HostManager(IHostRepository repository, TcpClientService tcpClientService)
{
    public Host Create()
    {
        return new Host("127.0.0.1");
    }

    public Host Create(
        int id,
        string ipAddress,
        string port = "22",
        string alias = "",
        HostType hostType = HostType.SSH,
        bool executable = false,
        string pattern = "")
    {
        return new Host(ipAddress, id, port, alias, hostType, executable, pattern);
    }

    public List<Host> GetList()
    {
        var hosts = repository.GetList();
        InitId(hosts);
        return hosts;

        void InitId(List<Host> hosts)
        {
            if (!hosts.All(h => h.Id == default)) return;

            for (int i = 0; i < hosts.Count; i++)
            {
                hosts[i].Id = i + 1;
            }

            repository.Update();
        }
    }

    public Host Add(Host host)
    {
        return repository.Add(host);
    }

    public void Update(Host host)
    {
        var oldHost = GetList().Single(h => h.Id == host.Id);
        oldHost.IpAddress = host.IpAddress;
        oldHost.Port = host.Port;
        oldHost.Alias = host.Alias;
        oldHost.HostType = host.HostType;
        oldHost.Executable = host.Executable;
        oldHost.Pattern = host.Pattern;

        repository.Update();
    }

    public void Remove(Host host)
    {
        repository.Remove(host);
    }

    public async Task<TcpResponse> RentAsync(Host host)
    {
        var rentAgentDto = new RentAgentDto
        {
            ConnectAddress = host.IpAddress,
            ConnectPort = host.Port
        };
        var response = await tcpClientService.RentAgentAsync(rentAgentDto);
        return response;
    }

    public string GetCommand(Host host, string serverHost, string rentPort)
    {
        return host.GetCommand(serverHost, rentPort);
    }

    public void Connect(Host host, string serverHost, string rentPort)
    {
        host.Connect(serverHost, rentPort);
    }

    public bool ImportOldHosts(string filePath)
    {
        try
        {
            var json = File.ReadAllText(filePath);
            var oldHostList = JsonSerializer.Deserialize<List<OldHost>>(json);
            var hostList = new List<Host>();

            foreach (var oldHost in oldHostList)
            {
                var host = new Host
                {
                    Alias = oldHost.alias,
                    IpAddress = oldHost.host,
                    Port = oldHost.port,
                    HostType = oldHost.type switch
                    {
                        "SSH" => HostType.SSH,
                        "RDP" => HostType.RDP,
                        _ => HostType.Other
                    },
                    Pattern = oldHost.pattern,
                    Executable = oldHost.executable
                };

                hostList.Add(host);
            }

            repository.AddRange(hostList);
            return true;
        }
        catch (Exception ex)
        {
            return false;
        }
    }
}