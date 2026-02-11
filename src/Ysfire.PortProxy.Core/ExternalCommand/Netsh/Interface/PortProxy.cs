using System.Text;

namespace Ysfire.PortProxy.ExternalCommand.Netsh.Interface;

public class PortProxy
{
    private const string CMD_PRIFIX = "netsh interface portproxy";

    public static void AddV4tov4(
        int listenport,
        string connectaddress,
        int connectport = 0,
        string listenaddress = "",
        string protocal = "tcp")
    {
        string cmd = CreateCmd("add v4tov4", listenport, connectaddress, connectport, listenaddress, protocal);
        CMD.Execute(cmd);
    }

    public static void SetV4tov4(
        int listenport,
        string connectaddress,
        int connectport = 0,
        string listenaddress = "",
        string protocal = "tcp")
    {
        string cmd = CreateCmd("set v4tov4", listenport, connectaddress, connectport, listenaddress, protocal);
        CMD.Execute(cmd);
    }

    public static void DeleteV4tov4(
        int listenport,
        string listenaddress = "",
        string protocal = "tcp")
    {
        string cmd = CreateCmd("delete v4tov4", listenport, listenaddress: listenaddress, protocal: protocal);
        CMD.Execute(cmd);
    }

    /// <summary>
    /// 生成命令字符串
    /// </summary>
    /// <param name="command"></param>
    /// <param name="listenport"></param>
    /// <param name="connectaddress"></param>
    /// <param name="connectport"></param>
    /// <param name="listenaddress"></param>
    /// <param name="protocal"></param>
    /// <returns></returns>
    protected static string CreateCmd(
        string command,
        int listenport,
        string connectaddress = "",
        int connectport = 0,
        string listenaddress = "",
        string protocal = "tcp")
    {
        var cmdStringBilder = new StringBuilder($"{CMD_PRIFIX} {command} listenport={listenport} ");

        if (!string.IsNullOrWhiteSpace(connectaddress))
        {
            cmdStringBilder.Append($"connectaddress={connectaddress} ");
        }

        if (connectport != 0)
        {
            cmdStringBilder.Append($"connectport={connectport} ");
        }

        if (!string.IsNullOrWhiteSpace(listenaddress))
        {
            cmdStringBilder.Append($"listenaddress={listenaddress} ");
        }

        if (!string.IsNullOrWhiteSpace(protocal))
        {
            cmdStringBilder.Append($"protocol={protocal}");
        }

        return cmdStringBilder.ToString();
    }
}