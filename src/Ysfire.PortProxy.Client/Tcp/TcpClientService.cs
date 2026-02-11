using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using Ysfire.PortProxy.Domains.Settings;
using Ysfire.PortProxy.DTO.Agents;
using Ysfire.PortProxy.DTO.Users;

namespace Ysfire.PortProxy.Tcp;

public class TcpClientService
{
    private readonly SettingManager _settingManager;

    public TcpClientService(SettingManager settingManager)
    {
        _settingManager = settingManager;
    }

    public TcpResponse Request(RequestMethod method, string jsonParam = "")
    {
        try
        {
            var setting = _settingManager.Get();

            if (string.IsNullOrWhiteSpace(setting.IpAddress)) return new TcpResponse(false, "参数错误", "未设置【服务器地址】，请在系统设置中设置后重试。");
            if (setting.Port == 0) return new TcpResponse(false, "参数错误", "未设置【服务器端口】，请在系统设置中设置后重试。");
            if (string.IsNullOrWhiteSpace(setting.UserName)) return new TcpResponse(false, "参数错误", "未设置【用户名】，请在系统设置中设置后重试。");
            if (string.IsNullOrWhiteSpace(setting.PassWord)) return new TcpResponse(false, "参数错误", "未设置【密码】，请在系统设置中设置后重试。");

            TcpClient client = new(setting.IpAddress, setting.Port);
            TcpRequest tcpRequest = new(method, setting.UserName, setting.PassWord, jsonParam);
            var requestParam = JsonSerializer.Serialize(tcpRequest);

            // Send
            byte[] data = Encoding.UTF8.GetBytes(requestParam);
            NetworkStream stream = client.GetStream();
            stream.Write(data, 0, data.Length);

            // Receive the TcpServer response.
            data = new byte[1024];
            int bytes = stream.Read(data, 0, data.Length);
            string responseData = Encoding.UTF8.GetString(data, 0, bytes);

            // Close everything.
            stream.Close();
            client.Close();

            var result = JsonSerializer.Deserialize<TcpResponse>(responseData);
            return result;
        }
        catch (SocketException ex)
        {
            return new TcpResponse(false, "发生 Socket 异常", ex.Message);
        }
        catch (Exception ex)
        {
            return new TcpResponse(false, "发生未处理异常", ex.Message);
        }
    }

    public Task<TcpResponse> TestConnectAsync()
    {
        return Task.Run(() => TestConnect());
    }

    public TcpResponse TestConnect()
    {
        return Request(RequestMethod.UnDefine);
    }

    public Task<TcpResponse> ChangePasswordAsync(ChangePasswordDto changePasswordDto)
    {
        return Task.Run(() => ChangePassword(changePasswordDto));
    }

    public TcpResponse ChangePassword(ChangePasswordDto changePasswordDto)
    {
        string jsonParam = JsonSerializer.Serialize(changePasswordDto);
        return Request(RequestMethod.ChangePassword, jsonParam);
    }

    public Task<TcpResponse> RentAgentAsync(RentAgentDto rentAgentDto)
    {
        return Task.Run(() => RentAgent(rentAgentDto));
    }

    public TcpResponse RentAgent(RentAgentDto rentAgentDto)
    {
        string jsonParam = JsonSerializer.Serialize(rentAgentDto);
        return Request(RequestMethod.Rent, jsonParam);
    }
}