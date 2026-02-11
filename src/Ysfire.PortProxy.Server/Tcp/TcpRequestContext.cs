using System.Text.Json;

namespace Ysfire.PortProxy.Tcp;

public class TcpRequestContext(ITcpStrategy strategy, string jsonPram)
{
    public string Execute()
    {
        try
        {
            TcpResponse response = strategy?.Execute(jsonPram) ?? new TcpResponse(true, "连接成功", string.Empty);
            return JsonSerializer.Serialize(response);
        }
        catch (Exception ex)
        {
            return JsonSerializer.Serialize(new TcpResponse(false, "错误提示", ex.Message));
        }
    }
}