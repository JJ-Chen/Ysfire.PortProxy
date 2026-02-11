using Ysfire.PortProxy.Security;

namespace Ysfire.PortProxy.Tcp;

/// <summary>
/// 请求模型
/// </summary>
public class TcpRequest
{
    public TcpRequest()
    {
    }

    public TcpRequest(RequestMethod method, string userName, string password, string jsonParam)
    {
        Method = method;
        UserName = userName;
        SetPassword(password);
        JsonParam = jsonParam;
    }

    public RequestMethod Method { get; set; }
    public string UserName { get; set; }
    public string Password { get; set; }
    public string JsonParam { get; set; }

    private void SetPassword(string password)
    {
        Password = MD5.ComputeHash(UserName + password);
    }
}